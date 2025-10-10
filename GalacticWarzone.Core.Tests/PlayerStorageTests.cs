using System.Text.Json;
using GalacticWarzone.Core;
using Xunit;

namespace GalacticWarzone.Core.Tests;

public sealed class PlayerStorageTests
{
    [Fact]
    public void LoadLegacyPlayerWithoutShip_AssignsDefaultShip()
    {
        var legacyPlayers = new[]
        {
            new LegacyPlayer
            {
                Name = "Legacy",
                Sector = 2,
                Credits = 500,
                LastSeenUtc = DateTime.UtcNow
            }
        };

        var json = JsonSerializer.Serialize(legacyPlayers, new JsonSerializerOptions { WriteIndented = true });
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, json);

            var players = PlayerStorage.Load(path);
            Assert.True(players.TryGetValue("Legacy", out var player));
            Assert.NotNull(player.Ship);

            var summary = ShipMetrics.CreateSummary(player.Ship);
            Assert.Equal("Sidewinder Mk I", summary.ClassName);
            Assert.Equal(7, summary.PowerUsed);
            Assert.Equal(10, summary.CargoCapacity);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    private sealed class LegacyPlayer
    {
        public string Name { get; set; } = string.Empty;
        public int Sector { get; set; } = 0;
        public int Credits { get; set; } = 0;
        public DateTime LastSeenUtc { get; set; } = DateTime.UtcNow;
    }
}
