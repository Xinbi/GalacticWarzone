# Trading Quickstart

This repository now ships with a JSON-driven commodities and port catalog plus runtime services for dynamic markets. Follow the steps below to try the feature quickly.

## 1. Build & Run the API

From the repository root:

```bash
dotnet run --project GalacticWarzone.Server
```

The server listens on `http://localhost:5080` and exposes the minimal API plus the new trading endpoints under `/api/v1`.

## 2. Create or Login a Player

Use any HTTP client (curl, REST client, Swagger UI) to log in. The response now contains both the original player payload and the trading state (credits, cargo, docked port, etc.).

```bash
curl -X POST http://localhost:5080/api/v1/player/login \
  -H 'Content-Type: application/json' \
  -d '{"name": "Ace"}'
```

New commanders start in sector `sol` with 1 000 credits, an empty 20-unit cargo hold, and are automatically docked at `alpha_prime` for convenience.

## 3. Inspect a Port Market

```bash
curl http://localhost:5080/api/v1/ports/alpha_prime/market
```

The response shows the current stock levels and dynamically computed prices for every commodity carried by Alpha Prime Station.

## 4. Buy & Sell Cargo

Before trading, make sure you are docked at the target port (the login flow already docks you at Alpha Prime). The endpoints validate credits, cargo capacity, and stock ownership automatically.

```bash
# Buy 3 units of iron ore
curl -X POST http://localhost:5080/api/v1/trade/Ace/buy \
  -H 'Content-Type: application/json' \
  -d '{"portId":"alpha_prime","itemId":"ore.iron","qty":3}'

# Sell 1 unit of iron ore back to the station
curl -X POST http://localhost:5080/api/v1/trade/Ace/sell \
  -H 'Content-Type: application/json' \
  -d '{"portId":"alpha_prime","itemId":"ore.iron","qty":1}'
```

Responses echo the updated trading state (credits, cargo manifest, and docking info). Stock levels persist to the JSON files in `data/ports`, so repeated calls demonstrate price pressure as supply changes.

## 5. Dock at Another Port (optional)

```bash
curl -X POST http://localhost:5080/api/v1/trade/Ace/dock \
  -H 'Content-Type: application/json' \
  -d '{"portId":"barnaby_agri"}'
```

Every port lies in the same sector for now, so docking always succeeds. Listing that market will reveal agricultural discounts and different stock levels.

---

The trading services (`JsonCommodityCatalog`, `JsonPortRepository`, `SimplePricingService`, and `TradeService`) are fully DI friendly and unit-tested. You can embed them in other hosts or replace the JSON backends with alternative implementations when persistence requirements evolve.
