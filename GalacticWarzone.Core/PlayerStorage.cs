using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using GalacticWarzone.Core.Templates;

namespace GalacticWarzone.Core;

public static class PlayerStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static Dictionary<string, Player> Load(string path)
    {
        if (!File.Exists(path)) return new(StringComparer.OrdinalIgnoreCase);

        var json = File.ReadAllText(path);
        var data = JsonSerializer.Deserialize<List<Player>>(json, SerializerOptions)!;

        foreach (var player in data)
        {
            if (player.LastSeenUtc == default)
            {
                player.LastSeenUtc = DateTime.UtcNow;
            }

            if (player.Ship is null)
            {
                player.Ship = ShipBuilder.Create("Sidewinder Mk I");
            }

            NormalizeShip(player.Ship);
        }

        return data.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
    }

    public static void Save(string path, Dictionary<string, Player> players)
    {
        foreach (var player in players.Values)
        {
            if (player.Ship is null)
            {
                player.Ship = ShipBuilder.Create("Sidewinder Mk I");
            }

            NormalizeShip(player.Ship);
        }

        var list = players.Values.OrderBy(p => p.Name).ToList();
        File.WriteAllText(path, JsonSerializer.Serialize(list, SerializerOptions));
    }

    private static void NormalizeShip(Ship ship)
    {
        ship.Reactor ??= new Reactor();
        ship.Hardpoints ??= new List<Module>();
        ship.Utilities ??= new List<Module>();
        ship.Internals ??= new List<Module>();

        ShipMetrics.UpdateDerivedProperties(ship);
    }
}
