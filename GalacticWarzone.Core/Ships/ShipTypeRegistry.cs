namespace GalacticWarzone.Core.Ships;

public static class ShipTypeRegistry
{
    private static readonly Dictionary<string, Type> _map = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Register a ship spec type for one or more id prefixes (e.g., "ship.").</summary>
    public static void Register<T>(params string[] idPrefixes) where T : ShipSpec
    {
        foreach (var p in idPrefixes)
        {
            if (string.IsNullOrWhiteSpace(p)) throw new ArgumentException("Empty id prefix.");
            _map[p] = typeof(T);
        }
    }

    /// <summary>Resolve a JSON ship Id (e.g., "ship.sidewinder") to the registered ship spec type.</summary>
    public static Type? Resolve(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        var match = _map.Keys
            .Where(k => id.Contains(k, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(k => k.Length)
            .FirstOrDefault();
        return match is null ? null : _map[match];
    }

    public static void Reset() => _map.Clear();

    public static void RegisterDefaults()
    {
        // today your ships deserialize as ShipSpec; later you can add subclasses (e.g., FactionShipSpec)
        Register<ShipSpec>("ship.");
    }
}