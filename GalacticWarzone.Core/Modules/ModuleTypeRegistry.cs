using GalacticWarzone.Core.Modules.Core;

namespace GalacticWarzone.Core.Modules;

public static class ModuleTypeRegistry
{
    private static readonly Dictionary<string, Type> _map = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Register a module spec type for one or more id prefixes (e.g., "core.powerplant").</summary>
    public static void Register<T>(params string[] idPrefixes) where T : ModuleSpecBase
    {
        foreach (var p in idPrefixes)
        {
            if (string.IsNullOrWhiteSpace(p)) throw new ArgumentException("Empty id prefix.");
            _map[p] = typeof(T);
        }
    }

    /// <summary>Resolve a JSON module Id (e.g., "core.powerplant.2e") to the registered spec type.</summary>
    public static Type? Resolve(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        // longest-prefix match so "core.plating.reactive" prefers "core.plating" over "core."
        var match = _map.Keys
            .Where(k => id.Contains(k, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(k => k.Length)
            .FirstOrDefault();
        return match is null ? null : _map[match];
    }

    /// <summary>Clear all registrations (useful in tests).</summary>
    public static void Reset() => _map.Clear();

    /// <summary>Register GW core types.</summary>
    public static void RegisterDefaults()
    {
        Register<PowerPlant>("core.powerplant");
        Register<Thruster>("core.thrusters");
        Register<PhaseDrive>("core.phasedrive");
        Register<LifeSupport>("core.lifesupport");
        Register<CapacitorBank>("core.capacitor");
        Register<Sensor>("core.sensor");
        Register<FuelTank>("core.fueltank");
        Register<HullPlating>("core.plating");
        // add optional/weapon types here as you create them
    }
}