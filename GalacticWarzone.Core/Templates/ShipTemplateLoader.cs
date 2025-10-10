using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GalacticWarzone.Core.Templates;

public static class ShipTemplateLoader
{
    private static readonly Dictionary<string, ShipTemplate> _templates = new(StringComparer.OrdinalIgnoreCase);
    private static bool _loaded;

    private static JsonSerializerOptions JsonOpts => new()
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        Converters = { new JsonStringEnumConverter() }
    };

    public static void LoadAll(string? root = null)
    {
        if (_loaded) return;
        root ??= Path.Combine(AppContext.BaseDirectory, "GameData", "Ships");
        if (!Directory.Exists(root)) return;

        foreach (var file in Directory.EnumerateFiles(root, "*.ship.json", SearchOption.AllDirectories))
        {
            var json = File.ReadAllText(file);
            var tpl = JsonSerializer.Deserialize<ShipTemplate>(json, JsonOpts)
                      ?? throw new InvalidDataException($"Invalid ship template: {file}");
            _templates[tpl.ClassName] = tpl;
        }

        _loaded = true;
    }

    public static ShipTemplate Get(string className)
    {
        LoadAll();
        if (_templates.TryGetValue(className, out var tpl))
            return tpl;
        throw new KeyNotFoundException($"No ship template found for '{className}'");
    }

    public static IEnumerable<string> AllClassNames()
    {
        LoadAll();
        return _templates.Keys.ToArray();
    }
}
