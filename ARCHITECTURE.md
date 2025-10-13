# Galactic Warzone Architecture

## Solution Topology
- **GalacticWarzone.Core** – core gameplay domain, including ship assembly, module registries, player persistence, and galaxy generation utilities consumed by other projects.【F:GalacticWarzone.Core/Templates/ShipAssembler.cs†L10-L176】【F:GalacticWarzone.Core/Templates/ModuleRegistry.cs†L11-L155】【F:GalacticWarzone.Core/PlayerStorage.cs†L11-L58】【F:GalacticWarzone.Core/GalaxyGenerator.cs†L7-L195】
- **GalacticWarzone.Server** – ASP.NET Core minimal API that boots template data, keeps the galaxy/player state in-memory, and exposes REST endpoints for clients.【F:GalacticWarzone.Server/Program.cs†L11-L164】
- **GalacticWarzone.Client** – .NET console client that logs in via the HTTP API and drives commands discovered at runtime for interacting with the galaxy.【F:GalacticWarzone.Client/Program.cs†L5-L44】【F:GalacticWarzone.Client/CommandRegistry.cs†L6-L28】
- **GalacticWarzone.Contracts** – shared record types exchanged between server and client, such as `PlayerView` and `ShipSummary` DTOs.【F:GalacticWarzone.Contracts/PlayerView.cs†L5-L11】【F:GalacticWarzone.Contracts/ShipSummary.cs†L3-L12】
- **GalacticWarzone.Core.Tests** – unit tests validating template loading, assembly, and equipment rules to prevent regressions in the domain model.【F:GalacticWarzone.Core.Tests/ShipAssemblerTests.cs†L9-L71】

## Runtime Flow
1. **Data discovery** – `GameDataLocator` walks upward from the app base directory to find the `GameData/` root and provides JSON serializer options shared across loaders.【F:GalacticWarzone.Core/Templates/GameDataLocator.cs†L9-L55】
2. **Template loading** – `HullLoader` and `ModuleRegistry` materialize hull and module definitions from `GameData`, normalizing empty collections and guarding against duplicates before caching them.【F:GalacticWarzone.Core/Templates/HullLoader.cs†L9-L128】【F:GalacticWarzone.Core/Templates/ModuleRegistry.cs†L11-L155】
3. **Ship construction** – `ShipAssembler` clones a hull template into a mutable `Ship`, applies default or installed loadouts, and enforces slot compatibility when equipping modules, while `ShipMetrics` derives summary statistics for UI/contract projections.【F:GalacticWarzone.Core/Templates/ShipAssembler.cs†L10-L179】【F:GalacticWarzone.Core/ShipMetrics.cs†L5-L46】
4. **World & player state** – `GalaxyGenerator` creates or loads the sector graph from disk, and `PlayerStorage` ensures persisted player records are rehydrated with valid ships through the assembler.【F:GalacticWarzone.Core/GalaxyGenerator.cs†L72-L195】【F:GalacticWarzone.Core/PlayerStorage.cs†L20-L58】
5. **Server endpoints** – on startup the server preloads ship templates, builds the in-memory galaxy and player dictionaries, and exposes REST routes (login, move, status, scan) that always reassemble ships before responding.【F:GalacticWarzone.Server/Program.cs†L19-L162】
6. **Client loop** – the console client authenticates once, prints the session summary, and then resolves typed commands to HTTP calls through a shared `CommandContext` so that new commands can be added without changing the main loop.【F:GalacticWarzone.Client/Program.cs†L13-L44】【F:GalacticWarzone.Client/CommandContext.cs†L3-L10】【F:GalacticWarzone.Client/CommandRegistry.cs†L8-L28】

## Content Pipeline
- **Schema** – `schema/item.schema.json` defines a single JSON schema for all ship items (reactors, hulls, weapons, utilities, internals), enforcing PascalCase keys, dot-namespaced IDs, numeric class/size constraints, hull-only base/slot requirements, and reactor output stats.【F:schema/item.schema.json†L1-L142】
- **Authoring guide** – `schema/README.md` captures naming conventions, slot restrictions, and the expectation to validate content after edits.【F:schema/README.md†L1-L13】
- **Content layout** – curated assets live under `content/`, organized by item type. For example, the Sidewinder hull reserves a thruster-specific utility slot and default loadout, while the Mk I reactor supplies starter power output under the unified schema.【F:content/hulls/hull.sidewinder.mki.json†L1-L96】【F:content/reactors/reactor.mki.json†L1-L18】【F:content/utilities/utility.thruster.mki.json†L1-L15】
- **Legacy migration** – `tools/migrate-legacy.js` scans legacy `GameData` JSON, normalizes identifiers and numeric classes, injects thruster slots where required, writes to the `content/` tree, and validates each item against the shared schema during conversion.【F:tools/migrate-legacy.js†L1-L183】
- **Validation** – `tools/validate-content.js` walks every `content/**/*.json` file, compiles the schema via AJV (or a bundled fallback), and fails the process with detailed diagnostics if any asset drifts from the spec.【F:tools/validate-content.js†L1-L94】
- **Tooling package** – `package.json` wires npm scripts (`migrate-content`, `validate-content`) so contributors can run the migration/validation workflow without remembering raw Node commands.【F:package.json†L1-L13】

## Persistence & Deployment Considerations
- Player records persist to JSON via `PlayerStorage` and include ship loadouts so the server can rebuild state on startup; ships default to a Sidewinder hull if data is missing or malformed.【F:GalacticWarzone.Core/PlayerStorage.cs†L20-L58】【F:GalacticWarzone.Core/Player.cs†L6-L13】
- Galaxy generation seeds a reproducible sector map and caches the result to disk, enabling deterministic worlds while allowing regeneration by deleting the saved `galaxy.json`.【F:GalacticWarzone.Core/GalaxyGenerator.cs†L72-L195】
- Because `HullLoader`/`ModuleRegistry` depend on the runtime `GameData` folder, project files copy the necessary JSON alongside binaries so both server and tests can load consistent data sets (see prior fixes in `fixes.md`).【F:GalacticWarzone.Core/Templates/GameDataLocator.cs†L23-L55】【F:fixes.md†L1-L15】

## How to Extend the Game Safely
1. Add or adjust item definitions under `content/`, then run `npm run validate-content` before committing to guarantee schema compliance.【F:package.json†L6-L12】【F:tools/validate-content.js†L23-L52】
2. If importing legacy assets, start with `npm run migrate-content` to convert them into the new structure and auto-fill required fields.【F:package.json†L6-L12】【F:tools/migrate-legacy.js†L88-L113】
3. Update server or client logic inside their respective projects, relying on Core services (`ShipAssembler`, `PlayerStorage`, etc.) to keep player state coherent and tests passing.【F:GalacticWarzone.Core/Templates/ShipAssembler.cs†L10-L176】【F:GalacticWarzone.Core.Tests/ShipAssemblerTests.cs†L11-L71】
