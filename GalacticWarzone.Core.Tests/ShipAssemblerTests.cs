using System;
using System.Linq;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Templates;
using Xunit;

namespace GalacticWarzone.Core.Tests;

public sealed class ShipAssemblerTests
{
    [Fact]
    public void Loads_Hull_And_DefaultLoadout_Builds_Sidewinder()
    {
        var ship = ShipAssembler.CreateHull("Sidewinder Mk I");
        var summary = ShipMetrics.CreateSummary(ship);

        Assert.Equal("Sidewinder Mk I", summary.ClassName);
        Assert.Equal(2, ship.Hardpoints.Count);
        Assert.Equal(2, ship.Utilities.Count);
        Assert.Equal(6, ship.Internals.Count);
        Assert.Equal("reactor.mki", ship.ReactorId);
        Assert.Equal(12, summary.PowerCap);
        Assert.Equal(7, summary.PowerUsed);
        Assert.Equal(10, summary.CargoCapacity);
        Assert.Equal("weapon.pulse.mki", ship.InstalledIds["HP-0"]);
        Assert.Equal("utility.shield.mki", ship.InstalledIds["UT-0"]);
        Assert.Equal("internal.cargopod.c1", ship.InstalledIds["IN-0"]);
    }

    [Fact]
    public void Equip_Invalid_Size_Throws()
    {
        var ship = ShipAssembler.CreateHull("Sidewinder Mk I", applyDefaultLoadout: false);
        Assert.Throws<InvalidOperationException>(() => ShipAssembler.EquipModule(ship, "HP-0", "weapon.pulse.mk2"));
    }

    [Fact]
    public void Equip_Invalid_Class_Throws()
    {
        var ship = ShipAssembler.CreateHull("Sidewinder Mk I", applyDefaultLoadout: false);
        Assert.Throws<InvalidOperationException>(() => ShipAssembler.EquipModule(ship, "IN-0", "internal.cargopod.c2"));
    }

    [Fact]
    public void Swap_Reactor_Respects_MaxClass()
    {
        var sidewinder = ShipAssembler.CreateHull("Sidewinder Mk I", applyDefaultLoadout: false);
        Assert.Throws<InvalidOperationException>(() => ShipAssembler.EquipReactor(sidewinder, "reactor.mk2"));

        var freighter = ShipAssembler.CreateHull("Freighter Mk I", applyDefaultLoadout: false);
        ShipAssembler.EquipReactor(freighter, "reactor.mk2");
        Assert.Equal(2, freighter.Reactor.Class);
        Assert.Equal("reactor.mk2", freighter.ReactorId);
    }

    [Fact]
    public void GetCompatibleModules_Returns_Filtered_List()
    {
        var ship = ShipAssembler.CreateHull("Sidewinder Mk I", applyDefaultLoadout: false);

        var hardpointOptions = ShipAssembler.GetCompatibleModules(ship, "HP-0").ToArray();
        Assert.Contains("weapon.pulse.mki", hardpointOptions);
        Assert.DoesNotContain("weapon.pulse.mk2", hardpointOptions);

        var internalOptions = ShipAssembler.GetCompatibleModules(ship, "IN-0").ToArray();
        Assert.Contains("internal.cargopod.c1", internalOptions);
        Assert.DoesNotContain("internal.cargopod.c2", internalOptions);

        var c2Options = ShipAssembler.GetCompatibleModules(ship, "IN-4").ToArray();
        Assert.Contains("internal.cargopod.c2", c2Options);
    }
}
