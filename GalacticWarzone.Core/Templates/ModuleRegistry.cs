using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GalacticWarzone.Core.Templates;

public static class ModuleRegistry
{
    public static readonly Dictionary<string, ReactorSpec> Reactors = new(StringComparer.OrdinalIgnoreCase);
    public static readonly Dictionary<string, WeaponSpec> Weapons = new(StringComparer.OrdinalIgnoreCase);
    public static readonly Dictionary<string, UtilitySpec> Utilities = new(StringComparer.OrdinalIgnoreCase);
    public static readonly Dictionary<string, InternalSpec> Internals = new(StringComparer.OrdinalIgnoreCase);

    private static readonly object _sync = new();
    private static bool _initialized;

    public static bool TryGet(string moduleId, out object? spec)
    {
        if (string.IsNullOrWhiteSpace(moduleId))
        {
            spec = null;
            return false;
        }

        var normalizedId = NormalizeId(moduleId);
        EnsureInitialized();

        if (Reactors.TryGetValue(normalizedId, out var reactor))
        {
            spec = reactor;
            return true;
        }

        if (Weapons.TryGetValue(normalizedId, out var weapon))
        {
            spec = weapon;
            return true;
        }

        if (Utilities.TryGetValue(normalizedId, out var utility))
        {
            spec = utility;
            return true;
        }

        if (Internals.TryGetValue(normalizedId, out var internalSpec))
        {
            spec = internalSpec;
            return true;
        }

        spec = null;
        return false;
    }

    public static ReactorSpec GetReactor(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id is required.", nameof(id));

        var normalizedId = NormalizeId(id);
        EnsureInitialized();
        if (!Reactors.TryGetValue(normalizedId, out var spec))
            throw new KeyNotFoundException($"Reactor '{normalizedId}' was not found.");
        return spec;
    }

    public static WeaponSpec GetWeapon(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id is required.", nameof(id));

        var normalizedId = NormalizeId(id);
        EnsureInitialized();
        if (!Weapons.TryGetValue(normalizedId, out var spec))
            throw new KeyNotFoundException($"Weapon '{normalizedId}' was not found.");
        return spec;
    }

    public static UtilitySpec GetUtility(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id is required.", nameof(id));

        var normalizedId = NormalizeId(id);
        EnsureInitialized();
        if (!Utilities.TryGetValue(normalizedId, out var spec))
            throw new KeyNotFoundException($"Utility '{normalizedId}' was not found.");
        return spec;
    }

    public static InternalSpec GetInternal(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Id is required.", nameof(id));

        var normalizedId = NormalizeId(id);
        EnsureInitialized();
        if (!Internals.TryGetValue(normalizedId, out var spec))
            throw new KeyNotFoundException($"Internal module '{normalizedId}' was not found.");
        return spec;
    }

    public static bool TryGetWeapon(string id, out WeaponSpec spec)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            spec = default!;
            return false;
        }

        EnsureInitialized();
        return Weapons.TryGetValue(NormalizeId(id), out spec!);
    }

    public static bool TryGetUtility(string id, out UtilitySpec spec)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            spec = default!;
            return false;
        }

        EnsureInitialized();
        return Utilities.TryGetValue(NormalizeId(id), out spec!);
    }

    public static bool TryGetInternal(string id, out InternalSpec spec)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            spec = default!;
            return false;
        }

        EnsureInitialized();
        return Internals.TryGetValue(NormalizeId(id), out spec!);
    }

    public static bool TryGetReactor(string id, out ReactorSpec spec)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            spec = default!;
            return false;
        }

        EnsureInitialized();
        return Reactors.TryGetValue(NormalizeId(id), out spec!);
    }

    private static void EnsureInitialized()
    {
        if (_initialized) return;
        lock (_sync)
        {
            if (_initialized) return;
            LoadModules();
            _initialized = true;
        }
    }

    private static void LoadModules()
    {
        Reactors.Clear();
        Weapons.Clear();
        Utilities.Clear();
        Internals.Clear();

        LoadModuleFiles("Modules/Reactors", "*.reactor.json", (ReactorSpec spec) => Reactors.Add(spec.Id, spec));
        LoadModuleFiles("Modules/Weapons", "*.weapon.json", (WeaponSpec spec) => Weapons.Add(spec.Id, spec));
        LoadModuleFiles("Modules/Utilities", "*.utility.json", (UtilitySpec spec) => Utilities.Add(spec.Id, spec));
        LoadModuleFiles("Modules/Internals", "*.internal.json", (InternalSpec spec) => Internals.Add(spec.Id, spec));
    }

    private static void LoadModuleFiles<TSpec>(string relativePath, string searchPattern, Action<TSpec> add)
    {
        var path = GameDataLocator.GetPath(relativePath);
        if (!Directory.Exists(path))
            return;

        foreach (var file in Directory.EnumerateFiles(path, searchPattern, SearchOption.AllDirectories))
        {
            using var stream = File.OpenRead(file);
            var spec = JsonSerializer.Deserialize<TSpec>(stream, GameDataLocator.JsonOptions);
            if (spec is null)
                throw new InvalidDataException($"Failed to load module spec from '{file}'.");

            var id = ExtractId(spec);
            if (string.IsNullOrWhiteSpace(id))
                throw new InvalidDataException($"Module spec in '{file}' is missing an Id.");

            id = NormalizeId(id);
            AssignId(spec, id);
            add(spec);
        }
    }

    private static string? ExtractId<TSpec>(TSpec spec)
    {
        return spec switch
        {
            ReactorSpec reactor => reactor.Id,
            ModuleSpecBase module => module.Id,
            _ => null
        };
    }

    private static void AssignId<TSpec>(TSpec spec, string id)
    {
        switch (spec)
        {
            case ReactorSpec reactor:
                reactor.Id = id;
                break;
            case ModuleSpecBase module:
                module.Id = id;
                break;
        }
    }

    private static string NormalizeId(string id)
    {
        return id.Trim();
    }
}
