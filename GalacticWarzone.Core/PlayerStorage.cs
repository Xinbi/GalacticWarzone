using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GalacticWarzone.Core;

public static class PlayerStorage
{
    public static Dictionary<string, Player> Load(string path)
    {
        if (!File.Exists(path)) return new(StringComparer.OrdinalIgnoreCase);

        var json = File.ReadAllText(path);
        var data = JsonSerializer.Deserialize<List<Player>>(json)!;

        foreach (var player in data)
        {
            if (player.LastSeenUtc == default)
            {
                player.LastSeenUtc = DateTime.UtcNow;
            }

            player.ShipLoadout ??= new List<string>();
            if (player.ShipLoadout.Count == 0)
            {
                player.ShipLoadout.AddRange(new[] { "Pulse Laser", "Deflector Shield" });
            }
        }

        return data.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);
    }

    public static void Save(string path, Dictionary<string, Player> players)
    {
        var list = players.Values.OrderBy(p => p.Name).ToList();
        var opts = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(path, JsonSerializer.Serialize(list, opts));
    }
}
