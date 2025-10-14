# Trading Quick Start

The new economy system loads commodities and ports from the `GameData` folder. When the galaxy is generated, `PortPlacementService` creates ports in roughly 20% of eligible sectors and stores them under `GameData/Ports`.

To experiment manually in a script or console project:

1. Load the commodity catalog and port repository.
   ```csharp
   var catalog = new JsonCommodityCatalog(GameDataLocator.CommoditiesFile);
   var ports = new JsonPortRepository(GameDataLocator.PortsDirectory);
   var pricing = new SimplePricingService();
   var trades = new TradeService(pricing, ports);
   ```

2. Fetch a port and inspect its market.
   ```csharp
   var port = ports.Get("alpha_prime");
   foreach (var (itemId, price, stock) in trades.ListMarket(port, catalog))
   {
       Console.WriteLine($"{itemId}: {stock} available @ {price} credits");
   }
   ```

3. Buy and sell items with a player.
   ```csharp
   var player = new Player { Name = "Demo", Credits = 5000 };
   player.Ship.CargoCapacity = 30; // ensure enough cargo space

   trades.Buy(port, "ore", 5, player, catalog);  // deducts credits, adds cargo, updates port stock
   trades.Sell(port, "ore", 2, player, catalog); // restores credits, reduces cargo, updates stock
   ```

All trade operations persist the updated port definition back to `GameData/Ports`, so the economy state survives between sessions.

## Client tips

In the console client you can `scan` a sector to see whether a port is present. When a port is available, use the new `land` (or `dock`) command to dock and view live market pricing pulled from the trading services.
