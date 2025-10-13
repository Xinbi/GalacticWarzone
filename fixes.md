# Fixes

## Summary
- Restored separation between ship hull definitions and ship build templates so template loader no longer picks up hull data.
- Added missing ship build templates for the Sidewinder Mk I and Freighter Mk I to match the expected derived stats.
- Created dedicated hull specs for all ships (including the Courier) under `GameData/Hulls` so the assembler can load consistent data.
- Ensured the new hull specs and all module definitions are copied alongside other game data during builds so the loader can discover them at runtime.
- Added thruster-capable utility slots (with starter thruster modules) to every hull so ships always reserve propulsion capacity under the unified content schema.

## Details
- Updated `HullLoader` to prefer `.hull.json` files from the new `GameData/Hulls` directory and to ignore template files that do not define slot identifiers when falling back to legacy locations.
- Reintroduced hull JSON for the Sidewinder and Freighter (and added one for the Courier) in the new directory, preserving default loadouts used by the assembler.
- Rebuilt the Sidewinder and Freighter ship templates in `GameData/Ships` with explicit module stats so the builder computes the correct power and cargo figures validated by the unit tests.
- Updated the core project file to include the `GameData/Hulls` assets and every module specification so they are deployed with the binaries.
- Augmented the migrated hull assets and migration tooling to inject `thruster`-restricted utility slots plus default thruster loadouts for consistency across ships.
