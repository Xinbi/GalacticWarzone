using GalacticWarzone.Core;
using Microsoft.Extensions.Logging;

namespace GalacticWarzone.Server.Infrastructure;

public sealed class PlayerDataService
{
    private readonly ServerFileSystem _files;
    private readonly ILogger<PlayerDataService> _logger;

    public PlayerDataService(ServerFileSystem files, ILogger<PlayerDataService> logger)
    {
        _files = files;
        _logger = logger;
    }

    public Task<Dictionary<string, Player>> LoadAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var players = PlayerStorage.Load(_files.PlayersFile);
        return Task.FromResult(players);
    }

    public Task SaveAsync(Dictionary<string, Player> players, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var path = _files.PlayersFile;
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        PlayerStorage.Save(path, players);
        _logger.LogInformation("Saved {Count} players to {Path}", players.Count, path);
        return Task.CompletedTask;
    }
}
