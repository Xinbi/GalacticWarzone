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

async function main() {
  const schema = JSON.parse(await fs.readFile(schemaPath, 'utf8'));
  const ajv = new Ajv({ allErrors: true, strict: false });
  const validate = ajv.compile(schema);

  const files = await collectJsonFiles(contentRoot);
  if (files.length === 0) {
    console.warn('No content files found to validate.');
    return;
  }

  let hasErrors = false;
  for (const file of files) {
    try {
      const data = JSON.parse(await fs.readFile(file, 'utf8'));
      if (!validate(data)) {
        hasErrors = true;
        reportErrors(file, validate.errors);
      }
    } catch (err) {
      hasErrors = true;
      console.error(`${path.relative(projectRoot, file)}: ${err.message}`);
    }
  }

  if (hasErrors) {
    process.exitCode = 1;
  } else {
    console.log(`Validated ${files.length} content item(s).`);
  }
}

async function collectJsonFiles(root) {
  const results = [];
  await walk(root, results);
  return results;
}

async function walk(current, results) {
  let entries;
  try {
    entries = await fs.readdir(current, { withFileTypes: true });
  } catch (err) {
    if (err.code === 'ENOENT') {
      return;
    }
    throw err;
  }

  for (const entry of entries) {
    const resolved = path.join(current, entry.name);
    if (entry.isDirectory()) {
      await walk(resolved, results);
    } else if (entry.isFile() && entry.name.endsWith('.json')) {
      results.push(resolved);
    }
  }
}

function reportErrors(filePath, errors) {
  const relative = path.relative(projectRoot, filePath);
  console.error(`${relative}:`);
  for (const err of errors || []) {
    const location = err.instancePath && err.instancePath.length > 0 ? err.instancePath : '(root)';
    console.error(`  ${location} ${err.message}`);
  }
}

main().catch((err) => {
  console.error(err.message);
  process.exitCode = 1;
});
