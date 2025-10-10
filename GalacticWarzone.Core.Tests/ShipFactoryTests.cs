using GalacticWarzone.Core;
using Xunit;

namespace GalacticWarzone.Core.Tests;

public sealed class ShipFactoryTests
{
    [Fact]
    public void NewSidewinderMk1_HasExpectedDerivedStats()
    {
        var ship = ShipFactory.NewSidewinderMk1();
        var summary = ShipMetrics.CreateSummary(ship);

        Assert.Equal(7, summary.PowerUsed);
        Assert.Equal(12, summary.PowerCap);
        Assert.Equal(10, summary.CargoCapacity);
    }
}
