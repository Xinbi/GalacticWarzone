#!/usr/bin/env node

const fs = require('fs/promises');
const path = require('path');
const Ajv = getAjv();

function getAjv() {
  try {
    return require('ajv');
  } catch (err) {
    if (err.code !== 'MODULE_NOT_FOUND') {
      throw err;
    }
    return require('./vendor/mini-ajv');
  }
}


const projectRoot = path.resolve(__dirname, '..');
const schemaPath = path.join(projectRoot, 'schema', 'item.schema.json');
const contentRoot = path.join(projectRoot, 'content');

const legacyRoots = [
  path.join(projectRoot, 'GameData', 'Modules', 'Reactors'),
  path.join(projectRoot, 'GameData', 'Hulls')
];

const sizeMap = {
  small: 1,
  medium: 2,
  large: 3
};

const hullBaselinesByName = {
  'Sidewinder Mk I': {
    class: 1,
    tags: ['starter', 'light_fighter', 'civilian'],
    base: {
      BaseCargoCapacity: 0,
      HullIntegrity: 100,
      Armor: 5,
      Mass: 12,
      BaseSpeed: 140,
      TurnRate: 55,
      SensorSig: 1,
      Crew: 1,
      FuelCapacity: 10,
      BasePowerDraw: 2
    },
    limits: {
      MaxReactorClass: 1
    }
  }
};

const reactorBaselinesById = {
  'reactor.mki': {
    tags: ['starter', 'civilian'],
    stats: {
      Output: 12,
      Mass: 2,
      Heat: 1,
      Reliability: 0.98,
      Cost: 1200
    }
  }
};

async function main() {
  const schema = JSON.parse(await fs.readFile(schemaPath, 'utf8'));
  const ajv = new Ajv({ allErrors: true, strict: false });
  const validate = ajv.compile(schema);

  const migrated = [];
  for (const root of legacyRoots) {
    const files = await collectJsonFiles(root);
    for (const file of files) {
      const legacy = JSON.parse(await fs.readFile(file, 'utf8'));
      const type = inferTypeFromPath(file);
      const item = migrateItem(type, legacy, file);
      validateItem(validate, item, file);
      await writeItem(item);
      migrated.push({ file, item });
    }
  }

  if (migrated.length === 0) {
    console.log('No legacy files discovered.');
  } else {
    for (const { file, item } of migrated) {
      console.log(`Migrated ${path.relative(projectRoot, file)} -> ${item.Id}`);
    }
  }
}

function inferTypeFromPath(filePath) {
  const lower = filePath.toLowerCase();
  if (lower.includes(`${path.sep}reactors${path.sep}`)) {
    return 'reactor';
  }
  if (lower.includes(`${path.sep}hulls${path.sep}`)) {
    return 'hull';
  }
  throw new Error(`Unable to infer item type for ${filePath}`);
}

async function collectJsonFiles(root) {
  try {
    const entries = await fs.readdir(root, { withFileTypes: true });
    const results = [];
    for (const entry of entries) {
      const resolved = path.join(root, entry.name);
      if (entry.isDirectory()) {
        const children = await collectJsonFiles(resolved);
        results.push(...children);
      } else if (entry.isFile() && entry.name.endsWith('.json')) {
        results.push(resolved);
      }
    }
    return results;
  } catch (err) {
    if (err.code === 'ENOENT') {
      return [];
    }
    throw err;
  }
}

function migrateItem(type, legacy, filePath) {
  switch (type) {
    case 'reactor':
      return migrateReactor(legacy, filePath);
    case 'hull':
      return migrateHull(legacy, filePath);
    default:
      throw new Error(`Unsupported type ${type}`);
  }
}

function migrateReactor(legacy, filePath) {
  const id = normalizeId(legacy.Id, ['reactor', slugFromName(legacy.Name)]);
  const baseline = reactorBaselinesById[id] || {};
  const stats = Object.assign({}, baseline.stats || {});

  if (legacy.Output !== undefined) stats.Output = Number(legacy.Output);
  if (legacy.Mass !== undefined) stats.Mass = Number(legacy.Mass);
  if (legacy.Heat !== undefined) stats.Heat = Number(legacy.Heat);
  if (legacy.Reliability !== undefined) stats.Reliability = Number(legacy.Reliability);
  if (legacy.Cost !== undefined) stats.Cost = Number(legacy.Cost);

  if (stats.Output === undefined) {
    throw new Error(`Reactor ${filePath} is missing Output`);
  }

  return {
    SchemaVersion: 1,
    Id: id,
    Name: legacy.Name || 'Unnamed Reactor',
    Type: 'reactor',
    Class: parseClass(legacy.Class, 1),
    Stats: stats,
    Tags: dedupeStrings(baseline.tags || legacy.Tags || [])
  };
}

function migrateHull(legacy, filePath) {
  const name = legacy.Name || legacy.ClassName;
  if (!name) {
    throw new Error(`Hull ${filePath} is missing a name`);
  }
  const baseline = hullBaselinesByName[name] || {};
  const id = normalizeId(legacy.Id, ['hull', slugFromName(name)]);
  const base = Object.assign({
    BaseCargoCapacity: numberOr(legacy.BaseCargoCapacity, baseline.base?.BaseCargoCapacity, 0),
    HullIntegrity: numberOr(legacy.HullIntegrity, baseline.base?.HullIntegrity, 0),
    Armor: numberOr(legacy.Armor, baseline.base?.Armor, 0),
    Mass: numberOr(legacy.Mass, baseline.base?.Mass, 0),
    BaseSpeed: numberOr(legacy.BaseSpeed, baseline.base?.BaseSpeed, 0),
    TurnRate: numberOr(legacy.TurnRate, baseline.base?.TurnRate, 0),
    SensorSig: numberOr(legacy.SensorSig, baseline.base?.SensorSig, 0),
    Crew: parseClass(legacy.Crew, baseline.base?.Crew ?? 0),
    FuelCapacity: numberOr(legacy.FuelCapacity, baseline.base?.FuelCapacity, 0),
    BasePowerDraw: numberOr(legacy.BasePowerDraw, baseline.base?.BasePowerDraw, 0)
  }, baseline.base || {});

  // ensure baseline overrides fill missing values
  for (const key of Object.keys(baseline.base || {})) {
    base[key] = baseline.base[key];
  }

  const limits = Object.assign({
    MaxReactorClass: parseClass(legacy.MaxReactorClass, baseline.limits?.MaxReactorClass || 1)
  }, baseline.limits || {});

  return {
    SchemaVersion: 1,
    Id: id,
    Name: name,
    Type: 'hull',
    Class: baseline.class || parseClass(legacy.Class, limits.MaxReactorClass || 1),
    Base: base,
    Limits: limits,
    Slots: {
      Hardpoints: (legacy.Hardpoints || []).map((slot, index) => ({
        SlotId: slot.SlotId || `HP-${index}`,
        MaxSize: parseSize(slot.MaxSize, 1),
        ...(Array.isArray(slot.Kinds) ? { Kinds: slot.Kinds.filter(Boolean) } : {})
      })),
      Utilities: (legacy.Utilities || []).map((slot, index) => ({
        SlotId: slot.SlotId || `UT-${index}`,
        MaxClass: parseClass(slot.MaxClass, baseline.class || limits.MaxReactorClass || 1),
        ...(Array.isArray(slot.Kinds) ? { Kinds: slot.Kinds.filter(Boolean) } : {})
      })),
      Internals: (legacy.Internals || []).map((slot, index) => ({
        SlotId: slot.SlotId || `IN-${index}`,
        MaxClass: parseClass(slot.MaxClass, baseline.class || limits.MaxReactorClass || 1),
        ...(Array.isArray(slot.Kinds) ? { Kinds: slot.Kinds.filter(Boolean) } : {})
      }))
    },
    DefaultLoadout: normalizeLoadout(legacy.DefaultLoadout || {}),
    Tags: dedupeStrings(baseline.tags || legacy.Tags || [])
  };
}

function parseSize(value, fallback) {
  if (value === undefined || value === null || value === '') {
    return fallback;
  }
  if (typeof value === 'number') {
    return value;
  }
  const lower = String(value).toLowerCase();
  if (sizeMap[lower]) {
    return sizeMap[lower];
  }
  const numeric = parseInt(lower.replace(/[^0-9]/g, ''), 10);
  if (!Number.isNaN(numeric)) {
    return numeric;
  }
  return fallback;
}

function parseClass(value, fallback) {
  if (value === undefined || value === null || value === '') {
    return fallback;
  }
  if (typeof value === 'number') {
    return value;
  }
  const numeric = parseInt(String(value).replace(/[^0-9]/g, ''), 10);
  if (!Number.isNaN(numeric)) {
    return numeric;
  }
  return fallback;
}

function numberOr(...values) {
  for (const value of values) {
    if (value === undefined || value === null) {
      continue;
    }
    const num = Number(value);
    if (!Number.isNaN(num)) {
      return num;
    }
  }
  return 0;
}

function normalizeLoadout(loadout) {
  const result = {};
  for (const [slot, value] of Object.entries(loadout)) {
    if (value === '') {
      result[slot] = null;
    } else if (value === undefined) {
      continue;
    } else {
      result[slot] = value;
    }
  }
  return result;
}

function normalizeId(value, fallbackSegments) {
  if (value && typeof value === 'string' && value.trim().length > 0) {
    return sanitizeId(value);
  }
  return sanitizeId(fallbackSegments.join('.'));
}

function sanitizeId(id) {
  const cleaned = id
    .trim()
    .toLowerCase()
    .replace(/[^a-z0-9.]+/g, '.')
    .replace(/\.mk\.(?=[ivxlcdm]+$)/g, '.mk')
    .replace(/\.([ivxlcdm]+)$/g, (match, numeral) => `.${numeral}`)
    .replace(/\.{2,}/g, '.')
    .replace(/^\.|\.$/g, '');
  return cleaned;
}

function slugFromName(name) {
  if (!name) return 'item';
  return name
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, '.')
    .replace(/\.mk\.(?=[ivxlcdm]+$)/g, '.mk')
    .replace(/\.{2,}/g, '.')
    .replace(/^\.|\.$/g, '');
}

function dedupeStrings(values) {
  const seen = new Set();
  const result = [];
  for (const value of values) {
    if (typeof value !== 'string') continue;
    const trimmed = value.trim();
    if (!trimmed) continue;
    const lower = trimmed.toLowerCase();
    if (seen.has(lower)) continue;
    seen.add(lower);
    result.push(lower);
  }
  return result;
}

async function writeItem(item) {
  const dir = path.join(contentRoot, `${item.Type}s`);
  await fs.mkdir(dir, { recursive: true });
  const filePath = path.join(dir, `${item.Id}.json`);
  await fs.writeFile(filePath, JSON.stringify(item, null, 2) + '\n');
}

function validateItem(validate, item, filePath) {
  if (!validate(item)) {
    const errorText = validate.errors
      .map((err) => `${err.instancePath || '(root)'} ${err.message}`)
      .join('; ');
    throw new Error(`Validation failed for ${filePath}: ${errorText}`);
  }
}

main().catch((err) => {
  console.error(err.message);
  process.exitCode = 1;
});
