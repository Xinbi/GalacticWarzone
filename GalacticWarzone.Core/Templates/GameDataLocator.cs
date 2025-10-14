using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GalacticWarzone.Core.Templates;

internal static class GameDataLocator
{
    private static readonly Lazy<JsonSerializerOptions> _options = new(() => new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() }
    });

    private static string? _gameDataPath;

    public static JsonSerializerOptions JsonOptions => _options.Value;

    public static string CommoditiesFile => GetPath("Commodities.json");

    public static string PortsDirectory => GetPath("Ports");

    public static string GetPath(params string[] segments)
    {
        var root = ResolveGameDataPath();
        if (segments.Length == 0)
        {
            return root;
        }

        return Path.Combine(new[] { root }.Concat(segments).ToArray());
    }

    private static string ResolveGameDataPath()
    {
        if (!string.IsNullOrEmpty(_gameDataPath))
        {
            return _gameDataPath!;
        }

        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            var candidate = Path.Combine(current.FullName, "GameData");
            if (Directory.Exists(candidate))
            {
                _gameDataPath = candidate;
                return candidate;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException($"Unable to locate GameData folder relative to '{AppContext.BaseDirectory}'.");
    }
}
