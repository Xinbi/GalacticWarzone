using GalacticWarzone.Contracts;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace GalacticWarzone.Core;

public sealed class Ship
{
    public string ClassName { get; set; } = "Sidewinder Mk I";
    public Reactor Reactor { get; set; } = Reactor.Core_Mk1();
    public List<Module> Hardpoints { get; set; } = new();
    public List<Module> Utilities { get; set; } = new();
    public List<Module> Internals { get; set; } = new();
    /// <summary>
    /// Base cargo capacity provided by the hull before internal modules add bonuses.
    /// </summary>
    public int CargoCapacity { get; set; } = 0;
    public int CargoUsed { get; set; } = 0;
    public int PowerUsed { get; set; } = 0;
    public int PowerCap { get; set; } = 0;
}

public sealed class Reactor
{
    public string Name { get; set; } = "Power Core Mk I";
    public int Class { get; set; } = 1;
    public int Output { get; set; } = 12;

    public static Reactor Core_Mk1() => new()
    {
        Name = "Power Core Mk I",
        Class = 1,
        Output = 12
    };
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SlotSize
{
    Small,
    Medium,
    Large
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ModuleType
{
    Weapon,
    Defense,
    Utility,
    Internal
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InternalClass
{
    C1,
    C2
}

public sealed class Module
{
    public string Name { get; set; } = string.Empty;
    public ModuleType Type { get; set; }
        = ModuleType.Utility;
    public SlotSize? HardpointSize { get; set; }
        = null;
    public InternalClass? InternalClass { get; set; }
        = null;
    public int PowerUse { get; set; } = 0;
    public int CargoBonus { get; set; } = 0;
    public int Tier { get; set; } = 1;

    public bool IsInstalled => !string.IsNullOrWhiteSpace(Name);
}

public static class ModuleCatalog
{
    public static Module PulseLaserMk1() => new()
    {
        Name = "Pulse Laser Mk I",
        Type = ModuleType.Weapon,
        HardpointSize = SlotSize.Small,
        PowerUse = 3
    };

    public static Module DeflectorShieldMk1() => new()
    {
        Name = "Deflector Shield Mk I",
        Type = ModuleType.Defense,
        PowerUse = 4
    };

    public static Module CargoPodC1() => new()
    {
        Name = "Cargo Pod C1",
        Type = ModuleType.Internal,
        InternalClass = InternalClass.C1,
        CargoBonus = 10,
        PowerUse = 0
    };

    public static Module EmptyHardpoint(SlotSize size) => new()
    {
        Name = string.Empty,
        Type = ModuleType.Weapon,
        HardpointSize = size,
        PowerUse = 0,
        Tier = 0
    };

    public static Module EmptyUtility() => new()
    {
        Name = string.Empty,
        Type = ModuleType.Utility,
        PowerUse = 0,
        Tier = 0
    };

    public static Module EmptyInternal(InternalClass internalClass) => new()
    {
        Name = string.Empty,
        Type = ModuleType.Internal,
        InternalClass = internalClass,
        CargoBonus = 0,
        PowerUse = 0,
        Tier = 0
    };
}

public static class ShipFactory
{
    public static Ship NewSidewinderMk1()
    {
        var ship = new Ship
        {
            ClassName = "Sidewinder Mk I",
            Reactor = Reactor.Core_Mk1(),
            CargoCapacity = 0,
            CargoUsed = 0
        };

        ship.Hardpoints.Add(ModuleCatalog.PulseLaserMk1());
        ship.Hardpoints.Add(ModuleCatalog.EmptyHardpoint(SlotSize.Small));

        ship.Utilities.Add(ModuleCatalog.DeflectorShieldMk1());
        ship.Utilities.Add(ModuleCatalog.EmptyUtility());

        ship.Internals.Add(ModuleCatalog.CargoPodC1());
        ship.Internals.Add(ModuleCatalog.EmptyInternal(InternalClass.C1));
        ship.Internals.Add(ModuleCatalog.EmptyInternal(InternalClass.C1));
        ship.Internals.Add(ModuleCatalog.EmptyInternal(InternalClass.C1));
        ship.Internals.Add(ModuleCatalog.EmptyInternal(InternalClass.C2));
        ship.Internals.Add(ModuleCatalog.EmptyInternal(InternalClass.C2));

        ShipMetrics.UpdateDerivedProperties(ship);
        return ship;
    }
}

public static class ShipMetrics
{
    public static ShipSummary CreateSummary(Ship ship)
    {
        if (ship is null) throw new ArgumentNullException(nameof(ship));

        var modules = GetAllModules(ship);
        var powerUsed = modules.Sum(m => m?.PowerUse ?? 0);
        var cargoCapacity = ship.CargoCapacity + ship.Internals.Sum(m => m?.CargoBonus ?? 0);
        var reactorOutput = ship.Reactor?.Output ?? ship.PowerCap;
        var internalsC1 = ship.Internals.Count(m => m?.InternalClass == InternalClass.C1);
        var internalsC2 = ship.Internals.Count(m => m?.InternalClass == InternalClass.C2);

        return new ShipSummary(
            ship.ClassName,
            powerUsed,
            reactorOutput,
            ship.CargoUsed,
            cargoCapacity,
            ship.Hardpoints.Count,
            ship.Utilities.Count,
            internalsC1,
            internalsC2);
    }

    public static string[] GetInstalledModuleNames(Ship ship)
    {
        if (ship is null) throw new ArgumentNullException(nameof(ship));

        return GetAllModules(ship)
            .Where(m => m is not null && m.IsInstalled)
            .Select(m => m!.Name)
            .ToArray();
    }

    public static void UpdateDerivedProperties(Ship ship)
    {
        if (ship is null) throw new ArgumentNullException(nameof(ship));

        ship.PowerCap = ship.Reactor?.Output ?? 0;
        ship.PowerUsed = GetAllModules(ship).Sum(m => m?.PowerUse ?? 0);
    }

    private static IEnumerable<Module?> GetAllModules(Ship ship)
    {
        foreach (var module in ship.Hardpoints)
            yield return module;
        foreach (var module in ship.Utilities)
            yield return module;
        foreach (var module in ship.Internals)
            yield return module;
    }
}
