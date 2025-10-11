class Ajv {
  constructor() {
    this.strict = false;
  }

  compile(schema) {
    const validate = (data) => {
      const errors = [];
      validate.errors = errors;
      validateAgainstSchema(schema, data, '', errors);
      return errors.length === 0;
    };
    validate.errors = [];
    return validate;
  }
}

function validateAgainstSchema(schema, data, path, errors) {
  if (!schema) {
    return true;
  }

  if (schema.allOf) {
    for (const subschema of schema.allOf) {
      validateAgainstSchema(subschema, data, path, errors);
    }
  }

  if (schema.if && schema.then) {
    applyConditional(schema, data, path, errors);
  }

  if (schema.type) {
    if (!checkType(schema.type, data)) {
      errors.push({ instancePath: path, message: `must be of type ${schema.type}` });
      return false;
    }
  }

  if (schema.const !== undefined) {
    if (data !== schema.const) {
      errors.push({ instancePath: path, message: `must be equal to constant` });
      return false;
    }
  }

  if (schema.enum && !schema.enum.includes(data)) {
    errors.push({ instancePath: path, message: `must be equal to one of the allowed values` });
    return false;
  }

  if (schema.pattern && typeof data === 'string') {
    const regex = new RegExp(schema.pattern);
    if (!regex.test(data)) {
      errors.push({ instancePath: path, message: `must match pattern ${schema.pattern}` });
    }
  }

  if (schema.minLength !== undefined && typeof data === 'string' && data.length < schema.minLength) {
    errors.push({ instancePath: path, message: `must NOT have fewer than ${schema.minLength} characters` });
  }

  if (schema.minimum !== undefined && typeof data === 'number' && data < schema.minimum) {
    errors.push({ instancePath: path, message: `must be >= ${schema.minimum}` });
  }

  if (schema.maximum !== undefined && typeof data === 'number' && data > schema.maximum) {
    errors.push({ instancePath: path, message: `must be <= ${schema.maximum}` });
  }

  if (schema.required && typeof data === 'object' && data !== null && !Array.isArray(data)) {
    for (const key of schema.required) {
      if (!(key in data)) {
        errors.push({ instancePath: path, message: `must have required property '${key}'` });
      }
    }
  }

  if (schema.properties && typeof data === 'object' && data !== null && !Array.isArray(data)) {
    for (const [key, subschema] of Object.entries(schema.properties)) {
      if (key in data) {
        const childPath = `${path}/${escapeJsonPointer(key)}`;
        validateAgainstSchema(subschema, data[key], childPath, errors);
      }
    }
  }

  if (schema.additionalProperties === false && typeof data === 'object' && data !== null && !Array.isArray(data)) {
    const allowed = new Set(Object.keys(schema.properties || {}));
    for (const key of Object.keys(data)) {
      if (!allowed.has(key)) {
        errors.push({ instancePath: path, message: `must NOT have additional properties` });
      }
    }
  } else if (schema.additionalProperties && typeof schema.additionalProperties === 'object' && typeof data === 'object' && data !== null && !Array.isArray(data)) {
    for (const key of Object.keys(data)) {
      if (!schema.properties || !(key in schema.properties)) {
        const childPath = `${path}/${escapeJsonPointer(key)}`;
        validateAgainstSchema(schema.additionalProperties, data[key], childPath, errors);
      }
    }
  }

  if (schema.type === 'array' && Array.isArray(data)) {
    if (schema.items) {
      data.forEach((item, index) => {
        const childPath = `${path}/${index}`;
        validateAgainstSchema(schema.items, item, childPath, errors);
      });
    }
  }

  if (schema.anyOf) {
    const passes = schema.anyOf.some((subschema) => {
      const tempErrors = [];
      validateAgainstSchema(subschema, data, path, tempErrors);
      return tempErrors.length === 0;
    });
    if (!passes) {
      errors.push({ instancePath: path, message: `must match a schema in anyOf` });
    }
  }

  return errors.length === 0;
}

function applyConditional(schema, data, path, errors) {
  if (!schema.if) {
    return;
  }
  const tempErrors = [];
  validateAgainstSchema(schema.if, data, path, tempErrors);
  if (tempErrors.length === 0 && schema.then) {
    validateAgainstSchema(schema.then, data, path, errors);
  }
}

function checkType(type, data) {
  if (Array.isArray(type)) {
    return type.some((t) => checkType(t, data));
  }
  switch (type) {
    case 'object':
      return typeof data === 'object' && data !== null && !Array.isArray(data);
    case 'array':
      return Array.isArray(data);
    case 'string':
      return typeof data === 'string';
    case 'number':
      return typeof data === 'number' && Number.isFinite(data);
    case 'integer':
      return Number.isInteger(data);
    case 'boolean':
      return typeof data === 'boolean';
    case 'null':
      return data === null;
    default:
      return true;
  }
}

function escapeJsonPointer(key) {
  return key.replace(/~/g, '~0').replace(/\//g, '~1');
}

module.exports = Ajv;
