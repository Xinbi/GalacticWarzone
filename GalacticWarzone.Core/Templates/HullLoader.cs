using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GalacticWarzone.Core.Templates;

public static class HullLoader
{
    private static readonly Dictionary<string, HullTemplate> _hulls = new(StringComparer.OrdinalIgnoreCase);
    private static readonly object _sync = new();
    private static bool _initialized;

    public static HullTemplate Get(string className)
    {
        if (string.IsNullOrWhiteSpace(className))
            throw new ArgumentException("Class name is required.", nameof(className));

        EnsureInitialized();

        if (!_hulls.TryGetValue(className, out var template))
            throw new KeyNotFoundException($"Hull template '{className}' was not found.");

        return Clone(template);
    }

    public static IReadOnlyCollection<string> AllClassNames()
    {
        EnsureInitialized();
        return _hulls.Keys.ToArray();
    }

    private static void EnsureInitialized()
    {
        if (_initialized) return;
        lock (_sync)
        {
            if (_initialized) return;
            LoadHulls();
            _initialized = true;
        }
    }

    private static void LoadHulls()
    {
        _hulls.Clear();

        if (TryLoadFrom(GameDataLocator.GetPath("Hulls"), "*.hull.json"))
            return;

        if (TryLoadFrom(GameDataLocator.GetPath("Ships"), "*.hull.json"))
            return;

        TryLoadFrom(GameDataLocator.GetPath("Ships"), "*.ship.json", skipIfSlotsMissing: true);
    }

    private static bool TryLoadFrom(string path, string searchPattern, bool skipIfSlotsMissing = false)
    {
        if (!Directory.Exists(path))
            return false;

        var loaded = false;

        foreach (var file in Directory.EnumerateFiles(path, searchPattern, SearchOption.AllDirectories))
        {
            using var stream = File.OpenRead(file);
            var template = JsonSerializer.Deserialize<HullTemplate>(stream, GameDataLocator.JsonOptions);
            if (template is null || string.IsNullOrWhiteSpace(template.ClassName))
                throw new InvalidDataException($"Failed to load hull template from '{file}'.");

            template.DefaultLoadout ??= new Dictionary<string, string?>();
            template.Hardpoints ??= new List<HardpointSlot>();
            template.Utilities ??= new List<UtilitySlot>();
            template.Internals ??= new List<InternalSlot>();

            if (skipIfSlotsMissing && !HasSlotIdentifiers(template))
                continue;

            if (_hulls.ContainsKey(template.ClassName))
                throw new InvalidDataException($"Duplicate hull class '{template.ClassName}' detected in '{file}'.");

            _hulls.Add(template.ClassName, Normalize(template));
            loaded = true;
        }

        return loaded;
    }

    private static bool HasSlotIdentifiers(HullTemplate template)
    {
        static bool HasIds<TSlot>(IEnumerable<TSlot> slots, Func<TSlot, string> selector)
            => slots.Any(slot => !string.IsNullOrWhiteSpace(selector(slot)));

        return HasIds(template.Hardpoints, slot => slot.SlotId)
            || HasIds(template.Utilities, slot => slot.SlotId)
            || HasIds(template.Internals, slot => slot.SlotId);
    }

    private static HullTemplate Normalize(HullTemplate template)
    {
        template.DefaultLoadout = new Dictionary<string, string?>(template.DefaultLoadout, StringComparer.OrdinalIgnoreCase);
        return template;
    }

    private static HullTemplate Clone(HullTemplate template)
    {
        return new HullTemplate
        {
            ClassName = template.ClassName,
            BaseCargoCapacity = template.BaseCargoCapacity,
            MaxReactorClass = template.MaxReactorClass,
            Hardpoints = template.Hardpoints.Select(slot => new HardpointSlot
            {
                SlotId = slot.SlotId,
                MaxSize = slot.MaxSize
            }).ToList(),
            Utilities = template.Utilities.Select(slot => new UtilitySlot
            {
                SlotId = slot.SlotId
            }).ToList(),
            Internals = template.Internals.Select(slot => new InternalSlot
            {
                SlotId = slot.SlotId,
                MaxClass = slot.MaxClass
            }).ToList(),
            DefaultLoadout = new Dictionary<string, string?>(template.DefaultLoadout, StringComparer.OrdinalIgnoreCase)
        };
    }
}
