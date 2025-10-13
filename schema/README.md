# Content Item Schema

All ship item data (reactors, hulls, weapons, utilities, internals) is described with the shared [`item.schema.json`](./item.schema.json) document.

- Keys are PascalCase to match engine conventions (`SchemaVersion`, `BasePowerDraw`, etc.).
- `Id` values are lowercase, dot-separated namespaces (e.g. `reactor.mki`, `hull.sidewinder.mki`).
- `Type` selects one of the supported item categories: `reactor`, `hull`, `weapon`, `utility`, or `internal`.
- `Class` is numeric only (the UI renders `C{Class}` when needed).
- Slot constraints use numeric `MaxSize`/`MaxClass` values. Optional `Kinds` arrays restrict compatible item types (e.g. hulls reserve a utility slot with `Kinds: ["thruster"]`).
- Empty slots in `DefaultLoadout` are represented by `null` instead of empty strings.
- Hulls must define `BasePowerDraw` so passive systems consume power even without modules.

Run `node tools/validate-content.js` after authoring content to ensure assets conform to the schema.
