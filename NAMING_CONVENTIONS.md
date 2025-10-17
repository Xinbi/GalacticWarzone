# Naming Conventions

> **Purpose:**  
> Keep class names consistent and meaningful across **Galactic Warzone**.  
> Each suffix or term signals *where* a class lives in the architecture and *what role* it serves.

---

## 🔩 Core Naming Suffixes

| **Suffix** | **Meaning** | **Example** |
|-------------|-------------|-------------|
| **Spec** | Static, author-defined data (usually from JSON). Never mutates at runtime. | `ShipSpec`, `ModuleSpec`, `PortSpec` |
| **State** | Live, mutable runtime data that changes during gameplay. | `PlayerState`, `ShipState`, `SectorState` |
| **Stats** | Computed, ephemeral numbers derived from `Spec` + `State`. Not stored. | `ShipStats`, `PlayerStats` |
| **View** | Data transfer object (DTO) or projection for UI / API / serialization. | `PlayerView`, `ShipView` |
| **Summary / Detail** | Lightweight vs. full `View` shapes. Optimization for lists vs. inspection. | `ShipSummary`, `ShipDetail` |
| **Ref** | Lightweight reference to another entity (id + name). | `ShipRef`, `FactionRef` |
| **Config / Options** | App-level configuration or generator options. | `BalanceConfig`, `GalaxyGenOptions` |
| **Policy** | Encapsulated rule or restriction. Returns allowed / denied. | `MovementPolicy`, `DockingPolicy` |
| **Calculator** | Pure functions that compute results from inputs. | `CombatCalculator`, `TradeCalculator` |
| **Factory** | Creates domain objects from specs or blueprints. | `ShipFactory`, `PlayerFactory` |
| **Registry** | Read-only index of specs by id or prefix. | `ModuleTypeRegistry`, `ShipTypeRegistry` |
| **Repository** | Load / save `State` objects (domain persistence). | `PlayerRepository`, `ShipRepository` |
| **Store** | Low-level persistence adapter (file / SQL / memory). | `JsonPlayerStore`, `SqlShipStore` |
| **Command / Query** | App-layer request: “do X” or “get Y.” | `MovePlayerCommand`, `PlayerByNameQuery` |
| **Handler** | Executes a `Command` or `Query`. | `MovePlayerHandler`, `PlayerByNameHandler` |
| **Event** | Something that happened (append-only). | `PlayerMoved`, `ShipDamaged` |

---

## 🚀 Ship-Related Naming Pattern

| **Class** | **Purpose** |
|------------|-------------|
| **ShipSpec** | Defines what a ship *can* be — hull, base mass, slot layout. (Static JSON) |
| **ShipState** | The actual player ship instance — spec ID, installed modules, current hull, owner, etc. |
| **ShipStats** | Derived numbers like power, thrust, cargo, and DPS. Computed on demand. |
| **ShipView** | API/UI projection for displaying ship info. |
| **ShipSummary** | Lightweight view for list or leaderboard displays. |
| **ModuleSpec** | Static definition for a module: type, class, effects. |
| **ModuleRef** | Lightweight pointer to a module instance (id + name). |

---

## 🧑‍🚀 Player & World Naming Pattern

| **Class** | **Purpose** |
|------------|-------------|
| **PlayerState** | Canonical player record: name, sector, ship id, credits, etc. |
| **PlayerStats** | Derived metrics: total XP, efficiency, K/D ratio. |
| **PlayerView / Summary** | External projection for UI or API. |
| **SectorState** | Live sector data: ownership, port inventory, NPCs, etc. |
| **SectorMapView** | Projection of sectors for client map rendering. |
| **PortSpec / PortState** | Static definition vs. current trade data. |
| **FactionSpec / FactionState** | Lore data vs. current relationships and territory. |

---

## 📦 Infrastructure Naming Pattern

| **Class** | **Purpose** |
|------------|-------------|
| **JsonXStore / SqlXStore** | Concrete persistence adapters. |
| **CachedXRepository** | Repository with caching behavior. |
| **XTypeRegistry** | Loads and indexes all specs at startup. |

---

## 🧠 Suffix Clarification

| **Suffix** | **Layer** | **Mutable?** | **Stored?** | **Purpose** |
|-------------|------------|--------------|--------------|--------------|
| **Stats** | Domain / Logic | ❌ | ❌ | Derived numbers for calculations |
| **View** | API / UI | ❌ | Optional | Shape sent across boundaries |
| **Summary** | API / UI | ❌ | Optional | Lightweight version of a View |
| **Detail** | API / UI | ❌ | Optional | Expanded version of a View |

### TL;DR
- **Stats** → Internal math layer  
- **View** → External presentation layer  
- **Summary / Detail** → Payload optimization for list vs. full view  

---

## ⚔️ Anti-Patterns to Avoid

- Multiple nouns for the same concept (`AssembledShip`, `ShipInstance`, etc.) → pick **ShipState**  
- Persisting computed **Stats** — always recompute when needed  
- Treating **View** classes as domain models — keep them at the boundary  
- Generic “Helper,” “Manager,” or “Util” classes — use specific roles (`Factory`, `Calculator`, `Policy`)  

---

## 🧭 ID & Reference Conventions

| **Field** | **Meaning** |
|------------|-------------|
| **Id** | Stable unique identifier for a *State* object. |
| **SpecId** | Key linking a *State* to its static *Spec*. |
| **Ref** | `(Id, Name)` tuple for lightweight cross-links. |
| **Key** | Computed lookup value (e.g., `(sector, item)`). |

---

## 📁 Static Content & JSON

| **Type** | **Convention** |
|-----------|----------------|
| **File names** | `ship.sidewinder.1e.ship.json`, `core.reactor.2e.module.json` |
| **Fields** | `id`, `name`, `description`, `class`, `effects` |
| **Purpose** | All static files map to **Spec** classes — never to runtime **State**. |

---

## 🧰 Quick Reference

| **Question** | **Answer** |
|---------------|------------|
| Where does game logic live? | Inside `State` + `Policy` + `Calculator` |
| Where does static data live? | In `Spec` JSONs loaded by `Registry` |
| What do APIs return? | `View` (or `Summary` / `Detail`) objects |
| What persists between sessions? | Only `State` |
| What never mutates? | `Spec` |

---

*Last updated:* October 17, 2025 13:39 PST  
*Maintainer:* **Xinbi / Galactic Warzone Core Team**
