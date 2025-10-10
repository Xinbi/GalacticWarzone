# Galactic Warzone – Architecture Tenets

**Goal:**  
Async, turn-based multiplayer space strategy playable by anyone with a browser.  
Client–server model using REST + JSON over HTTPS.

---

## 1. Core Concepts
- **Async gameplay:** Players submit intents; the server resolves them on fixed ticks.  
- **Multiverse model:** Each *Universe* = one isolated galaxy (1k–5k sectors, 20–50 players max).  
- **Cycle:** Ends when the Cabal Homeworld is captured; Universe archived, new one spawns.  
- **Authoritative server:** All logic runs server-side; clients are display + input only.

---

## 2. Server Architecture
- **Stateless API layer** — authenticates, validates, queues actions.  
- **Action Queue** — durable FIFO (e.g., SQS, Kafka); holds pending player intents.  
- **Tick Workers** — one active per universe; apply actions deterministically, emit events.  
- **Storage**
  - Event Log (append-only)
  - Periodic Snapshots (state blobs)
  - Read Models (caches for leaderboards & queries)

---

## 3. Data Partitioning
- All data keyed by `universeId`.  
- Hot universes may use separate DBs or containers.  
- Archived universes become read-only and can hibernate.

---

## 4. Communication
### REST / JSON API (v1)
POST /v1/auth/login
GET /v1/universes
POST /v1/universes/join
GET /v1/universes/{uid}/me
GET /v1/universes/{uid}/sector/{sid}
POST /v1/universes/{uid}/actions
GET /v1/universes/{uid}/events?after=offset
- Include `X-Idempotency-Key` on every action.  
- Use optimistic concurrency via `clientStateVersion` or `ETag`.

---

## 5. Tick Loop
1. Load last snapshot + new events.  
2. Drain action queue up to tick cutoff.  
3. Validate + order actions.  
4. Apply rules deterministically.  
5. Persist events + snapshot.  
6. Publish updates to players.

---

## 6. PvP & World Logic
- Movement, trade, combat resolve per tick.  
- Fog-of-war computed server-side.  
- Deterministic tiebreakers: `receivedAt → playerGuid`.

---

## 7. Client Responsibilities
- Queue actions offline; send when online.  
- Poll or long-poll `/events?after=` for updates.  
- Maintain local cache with ETags.  
- Never trust client logic for game rules.

---

## 8. Security & Fairness
- JWT auth + refresh tokens.  
- Per-player rate limits.  
- Server-verified actions only.  
- Signed event receipts for auditing.

---

## 9. Ops & Telemetry
- Universe registry tracks capacity + status.  
- Metrics: tick lag, queue depth, actions/sec, time to Cabal.  
- Idle universes hibernate to reduce cost.

---

## 10. Testing & Determinism
- Fixed PRNG seeds for reproducible galaxies.  
- Property tests for invariants (no negative cargo, valid exits).  
- Simulation bots for soak tests across universes.
