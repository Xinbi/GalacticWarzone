using GalacticWarzone.Contracts;

namespace GalacticWarzone.Core;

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