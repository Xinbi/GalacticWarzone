using GalacticWarzone.Core.Trading;
using Xunit;

namespace GalacticWarzone.Core.Tests;

public sealed class PortsTradingTests
{
    [Fact]
    public void PriceRisesWhenStockFallsAndDropsWhenStockClimbs()
    {
        using var scope = new TestDataScope();
        var port = scope.Repository.GetPort("alpha_prime");
        var commodity = scope.Catalog.GetById("ore.iron");

        var baseline = scope.Pricing.GetPrice(port, commodity, port.GetStock(commodity.Id));
        var lowStock = scope.Pricing.GetPrice(port, commodity, 50);
        var highStock = scope.Pricing.GetPrice(port, commodity, 1200);

        Assert.True(lowStock > baseline);
        Assert.True(highStock < baseline);
    }

    [Fact]
    public void SpecialtyDiscountAppliedForMatchingCommodities()
    {
        using var scope = new TestDataScope();
        var port = scope.Repository.GetPort("alpha_prime");
        var commodity = scope.Catalog.GetById("ore.iron");

        var price = scope.Pricing.GetPrice(port, commodity, port.GetBaseline(commodity.Id));
        Assert.Equal(102m, price);
    }

    [Fact]
    public void PricingClampedWithinBounds()
    {
        using var scope = new TestDataScope();
        var port = scope.Repository.GetPort("cygnus_hub");
        var commodity = scope.Catalog.GetById("tech.components");

        var minPrice = scope.Pricing.GetPrice(port, commodity, 10_000);
        var maxPrice = scope.Pricing.GetPrice(port, commodity, 1);

        Assert.Equal(152m, minPrice);
        Assert.Equal(608m, maxPrice);
    }

    [Fact]
    public void BuyFailsWhenCreditsInsufficient()
    {
        using var scope = new TestDataScope();
        var player = new PlayerState { Credits = 10m };
        scope.TradeService.Dock(player, "alpha_prime");

        Assert.Throws<InvalidOperationException>(() => scope.TradeService.Buy("alpha_prime", "tech.components", 1, player));
    }

    [Fact]
    public void BuyFailsWhenCargoCapacityExceeded()
    {
        using var scope = new TestDataScope();
        var player = new PlayerState { CargoCapacity = 1 };
        scope.TradeService.Dock(player, "alpha_prime");

        Assert.Throws<InvalidOperationException>(() => scope.TradeService.Buy("alpha_prime", "ore.iron", 2, player));
    }

    [Fact]
    public void SellFailsWhenCargoMissing()
    {
        using var scope = new TestDataScope();
        var player = new PlayerState();
        scope.TradeService.Dock(player, "alpha_prime");

        Assert.Throws<InvalidOperationException>(() => scope.TradeService.Sell("alpha_prime", "ore.iron", 1, player));
    }

    [Fact]
    public void BuyReducesCreditsAndIncreasesCargo()
    {
        using var scope = new TestDataScope();
        var player = new PlayerState();
        scope.TradeService.Dock(player, "alpha_prime");
        var portBefore = scope.Repository.GetPort("alpha_prime");
        var commodity = scope.Catalog.GetById("ore.iron");
        var unitPrice = scope.Pricing.GetPrice(portBefore, commodity, portBefore.GetStock("ore.iron"));

        scope.TradeService.Buy("alpha_prime", "ore.iron", 3, player);

        Assert.Equal(1000m - (unitPrice * 3), player.Credits);
        Assert.Equal(3, player.GetCargo("ore.iron"));
        var portAfter = scope.Repository.GetPort("alpha_prime");
        Assert.Equal(portBefore.GetStock("ore.iron") - 3, portAfter.GetStock("ore.iron"));
    }

    [Fact]
    public void SellRestoresCreditsAndReducesCargo()
    {
        using var scope = new TestDataScope();
        var player = new PlayerState();
        scope.TradeService.Dock(player, "alpha_prime");
        var commodity = scope.Catalog.GetById("ore.iron");

        // buy two units first
        var portBeforeBuy = scope.Repository.GetPort("alpha_prime");
        var buyPrice = scope.Pricing.GetPrice(portBeforeBuy, commodity, portBeforeBuy.GetStock("ore.iron"));
        scope.TradeService.Buy("alpha_prime", "ore.iron", 2, player);
        var creditsAfterBuy = 1000m - (buyPrice * 2);
        Assert.Equal(creditsAfterBuy, player.Credits);

        var portBeforeSell = scope.Repository.GetPort("alpha_prime");
        var sellPrice = scope.Pricing.GetPrice(portBeforeSell, commodity, portBeforeSell.GetStock("ore.iron"));

        scope.TradeService.Sell("alpha_prime", "ore.iron", 1, player);

        Assert.Equal(creditsAfterBuy + sellPrice, player.Credits);
        Assert.Equal(1, player.GetCargo("ore.iron"));
        var portAfterSell = scope.Repository.GetPort("alpha_prime");
        Assert.Equal(portBeforeSell.GetStock("ore.iron") + 1, portAfterSell.GetStock("ore.iron"));
    }

    [Fact]
    public void DockSetsCurrentPort()
    {
        using var scope = new TestDataScope();
        var player = new PlayerState();

        scope.TradeService.Dock(player, "alpha_prime");

        Assert.Equal("alpha_prime", player.DockedPortId);
    }

    private sealed class TestDataScope : IDisposable
    {
        public TestDataScope()
        {
            var source = Path.Combine(AppContext.BaseDirectory, "data");
            DataPath = Path.Combine(Path.GetTempPath(), $"GWZ-Trading-{Guid.NewGuid():N}");
            CopyDirectory(source, DataPath);

            Catalog = new JsonCommodityCatalog(DataPath);
            Repository = new JsonPortRepository(DataPath);
            Pricing = new SimplePricingService();
            TradeService = new TradeService(Repository, Catalog, Pricing);
        }

        public string DataPath { get; }
        public JsonCommodityCatalog Catalog { get; }
        public JsonPortRepository Repository { get; }
        public SimplePricingService Pricing { get; }
        public TradeService TradeService { get; }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(DataPath))
                {
                    Directory.Delete(DataPath, true);
                }
            }
            catch
            {
                // swallow cleanup issues for tests
            }
        }

        private static void CopyDirectory(string sourceDir, string destinationDir)
        {
            if (!Directory.Exists(destinationDir))
            {
                Directory.CreateDirectory(destinationDir);
            }

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var destination = Path.Combine(destinationDir, Path.GetFileName(file)!);
                File.Copy(file, destination, overwrite: true);
            }

            foreach (var directory in Directory.GetDirectories(sourceDir))
            {
                var destination = Path.Combine(destinationDir, Path.GetFileName(directory)!);
                CopyDirectory(directory, destination);
            }
        }
    }
}
