using System;
using System.IO;
using System.Linq;
using GalacticWarzone.Core.Templates;
using Xunit;

namespace GalacticWarzone.Core.Tests;

public sealed class ShipBuilderTests
{
    private static readonly string DataRoot = Path.Combine(AppContext.BaseDirectory, "GameData", "Ships");

    private static void EnsureTemplatesLoaded()
    {
        ShipTemplateLoader.LoadAll(DataRoot);
    }

    [Fact]
    public void LoadAllTemplates_FindsExpectedShips()
    {
        EnsureTemplatesLoaded();

        var names = ShipTemplateLoader.AllClassNames().OrderBy(n => n).ToArray();

        Assert.Equal(3, names.Length);
        Assert.Contains("Courier Mk I", names);
        Assert.Contains("Freighter Mk I", names);
        Assert.Contains("Sidewinder Mk I", names);
    }

    [Theory]
    [InlineData("Sidewinder Mk I", 7, 12, 10)]
    [InlineData("Courier Mk I", 12, 20, 20)]
    [InlineData("Freighter Mk I", 11, 30, 60)]
    public void Create_ComputesDerivedStats(string className, int expectedPowerUsed, int expectedPowerCap, int expectedCargo)
    {
        EnsureTemplatesLoaded();

        var ship = ShipBuilder.Create(className);
        Assert.Equal(expectedPowerUsed, ship.PowerUsed);
        Assert.Equal(expectedPowerCap, ship.PowerCap);

        var summary = ShipMetrics.CreateSummary(ship);
        Assert.Equal(expectedPowerUsed, summary.PowerUsed);
        Assert.Equal(expectedPowerCap, summary.PowerCap);
        Assert.Equal(expectedCargo, summary.CargoCapacity);
    }
}
