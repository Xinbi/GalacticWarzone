using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;
using Xunit;

namespace GalacticWarzone.Core.Tests;

public sealed class PortsTradingTests
{
    [Fact]
    public void PortPlacement_RespectsConstraintsAndDensity()
    {
        var galaxy = BuildGalaxy(96, seed: 1001);
        using var tempDir = new TempDir();
        var catalog = new TestCommodityCatalog();
        var repo = new JsonPortRepository(tempDir.Path);
        var service = new PortPlacementService(repo, catalog);
        var opts = new PortPlacementOptions
        {
            PortDensity = 0.20,
            MinSectorIdAllowed = 18,
            MinGraphDistanceBetweenPorts = 3,
            RngSeed = 4242
        };

        var ports = service.GeneratePorts(galaxy, opts).ToList();

        Assert.NotEmpty(ports);
        Assert.All(ports, p => Assert.True(p.SectorId >= opts.MinSectorIdAllowed));

        var eligible = galaxy.Sectors.Where(s => s.SectorNumber >= opts.MinSectorIdAllowed && s.Links.Count > 0).ToList();
        var expectedCount = (int)Math.Round(eligible.Count * opts.PortDensity);
        Assert.Equal(expectedCount, ports.Count);

        var adjacency = galaxy.Sectors.ToDictionary(s => s.SectorNumber, s => s.Links.Values.ToList());
        for (int i = 0; i < ports.Count; i++)
        {
            for (int j = i + 1; j < ports.Count; j++)
            {
                var distance = GraphDistance(ports[i].SectorId, ports[j].SectorId, adjacency, opts.MinGraphDistanceBetweenPorts);
                Assert.True(distance >= opts.MinGraphDistanceBetweenPorts, $"Ports {ports[i].Id} and {ports[j].Id} too close: {distance}");
            }
        }
    }

    [Fact]
    public void PortPlacement_IsDeterministicWithSameSeed()
    {
        var galaxy = BuildGalaxy(96, seed: 55);
        var opts = new PortPlacementOptions
        {
            PortDensity = 0.20,
            MinSectorIdAllowed = 18,
            MinGraphDistanceBetweenPorts = 3,
            RngSeed = 9001
        };

        using var dirA = new TempDir();
        using var dirB = new TempDir();
        var catalog = new TestCommodityCatalog();
        var repoA = new JsonPortRepository(dirA.Path);
        var repoB = new JsonPortRepository(dirB.Path);
        var portsA = new PortPlacementService(repoA, catalog).GeneratePorts(galaxy, opts).Select(p => p.SectorId).OrderBy(x => x).ToList();
        var portsB = new PortPlacementService(repoB, catalog).GeneratePorts(galaxy, opts).Select(p => p.SectorId).OrderBy(x => x).ToList();

        Assert.Equal(portsA, portsB);
    }

    [Fact]
    public void PricingRespondsToStockAndSpecialties()
    {
        var pricing = new SimplePricingService();
        var ore = new Commodity("ore", "Ore", 40, "t");
        var port = new PortDef("port_1", "Station 1", 20, "mining", new PortMarket("port_1", new Dictionary<string, MarketLine>
        {
            ["ore"] = new("ore", 100, null)
        }));

        var basePrice = pricing.GetPrice(ore, port, port.Market.Lines["ore"], 100);
        Assert.Equal(30, basePrice); // 40 * 0.75

        var lowStock = pricing.GetPrice(ore, port, port.Market.Lines["ore"] with { Stock = 10 }, 100);
        Assert.True(lowStock > basePrice);

        var highStock = pricing.GetPrice(ore, port, port.Market.Lines["ore"] with { Stock = 400 }, 100);
        Assert.True(highStock < basePrice);

        var clamped = pricing.GetPrice(ore, port, port.Market.Lines["ore"] with { Stock = -500 }, 100);
        Assert.Equal(80, clamped); // 40 * 0.75 * 2.0

        var agriPort = port with { Specialty = "agri" };
        var agriPrice = pricing.GetPrice(ore, agriPort, port.Market.Lines["ore"], 100);
        Assert.True(agriPrice > basePrice); // agri ports dislike ore
    }

    [Fact]
    public void TradingBuyAdjustsCreditsCargoAndStock()
    {
        using var tempDir = new TempDir();
        var repo = new JsonPortRepository(tempDir.Path);
        var catalog = new TestCommodityCatalog();
        var port = CreatePort("port_buy", 22, "mining", oreStock: 200, foodStock: 200, techStock: 200);
        repo.Save(port);
        var service = new TradeService(new SimplePricingService(), repo);
        port = repo.Get("port_buy");

        var player = new Player { Credits = 10_000 };
        player.Ship.CargoCapacity = 50;

        var orePrice = service.ListMarket(port, catalog).First(x => x.itemId == "ore").price;
        service.Buy(port, "ore", 10, player, catalog);

        Assert.Equal(10_000 - orePrice * 10, player.Credits);
        Assert.Equal(10, player.Cargo["ore"]);
        Assert.Equal(190, port.Market.Lines["ore"].Stock);

        var saved = repo.Get("port_buy");
        Assert.Equal(190, saved.Market.Lines["ore"].Stock);
    }

    [Fact]
    public void TradingBuyHonorsLimits()
    {
        using var tempDir = new TempDir();
        var repo = new JsonPortRepository(tempDir.Path);
        var catalog = new TestCommodityCatalog();
        var port = CreatePort("port_limits", 25, "agri", oreStock: 100, foodStock: 300, techStock: 120);
        repo.Save(port);
        var service = new TradeService(new SimplePricingService(), repo);
        port = repo.Get("port_limits");

        var player = new Player { Credits = 100 };
        player.Ship.CargoCapacity = 5;

        Assert.Throws<InvalidOperationException>(() => service.Buy(port, "ore", 10, player, catalog));

        player.Credits = 10_000;
        Assert.Throws<InvalidOperationException>(() => service.Buy(port, "ore", 6, player, catalog));
    }

    [Fact]
    public void TradingSellAdjustsCreditsAndRestoresStock()
    {
        using var tempDir = new TempDir();
        var repo = new JsonPortRepository(tempDir.Path);
        var catalog = new TestCommodityCatalog();
        var port = CreatePort("port_sell", 30, "hi_tech", oreStock: 150, foodStock: 150, techStock: 300);
        repo.Save(port);
        var service = new TradeService(new SimplePricingService(), repo);
        port = repo.Get("port_sell");

        var player = new Player { Credits = 500 };
        player.Ship.CargoCapacity = 50;
        player.Cargo["tech"] = 5;

        var techPrice = service.ListMarket(port, catalog).First(x => x.itemId == "tech").price;
        service.Sell(port, "tech", 5, player, catalog);

        Assert.Equal(500 + techPrice * 5, player.Credits);
        Assert.Equal(0, player.Cargo["tech"]);
        Assert.Equal(305, port.Market.Lines["tech"].Stock);
        var saved = repo.Get("port_sell");
        Assert.Equal(305, saved.Market.Lines["tech"].Stock);

        Assert.Throws<InvalidOperationException>(() => service.Sell(port, "tech", 1, player, catalog));
    }

    private static GalaxyData BuildGalaxy(int targetSectors, int seed)
    {
        var generated = GalaxyGenerator.Generate(targetSectors, seed);
        return new GalaxyData(seed, generated.Values.ToList());
    }

    private static int GraphDistance(int start, int target, Dictionary<int, List<int>> adjacency, int maxDepth)
    {
        if (start == target)
        {
            return 0;
        }

        var queue = new Queue<(int node, int depth)>();
        var seen = new HashSet<int> { start };
        queue.Enqueue((start, 0));

        while (queue.Count > 0)
        {
            var (node, depth) = queue.Dequeue();
            if (depth >= maxDepth)
            {
                continue;
            }

            if (!adjacency.TryGetValue(node, out var neighbors))
            {
                continue;
            }

            foreach (var neighbor in neighbors)
            {
                if (!seen.Add(neighbor))
                {
                    continue;
                }

                if (neighbor == target)
                {
                    return depth + 1;
                }

                queue.Enqueue((neighbor, depth + 1));
            }
        }

        return int.MaxValue;
    }

    private static PortDef CreatePort(string id, int sectorId, string specialty, int oreStock, int foodStock, int techStock)
    {
        var market = new PortMarket(id, new Dictionary<string, MarketLine>(StringComparer.OrdinalIgnoreCase)
        {
            ["ore"] = new("ore", oreStock, null),
            ["food"] = new("food", foodStock, null),
            ["tech"] = new("tech", techStock, null)
        });
        return new PortDef(id, $"Station {sectorId}", sectorId, specialty, market);
    }

    private sealed class TestCommodityCatalog : ICommodityCatalog
    {
        private readonly Dictionary<string, Commodity> _commodities = new(StringComparer.OrdinalIgnoreCase)
        {
            ["ore"] = new("ore", "Ore", 40, "t"),
            ["food"] = new("food", "Food", 25, "crates"),
            ["tech"] = new("tech", "Tech", 120, "modules")
        };

        public Commodity Get(string id) => _commodities[id];

        public IReadOnlyDictionary<string, Commodity> All => _commodities;
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; }

        public TempDir()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Path))
                {
                    Directory.Delete(Path, recursive: true);
                }
            }
            catch
            {
                // ignore clean-up issues
            }
        }
    }
}
