using GalacticWarzone.Server.Infrastructure;

namespace GalacticWarzone.Server.Commands;

public sealed class SaveGameCommand : ICommand
{
    public string Name => "save-game";
    public string Description => "Persist the current player state";

    private readonly PlayerDataService _players;

    public SaveGameCommand(PlayerDataService players)
    {
        _players = players;
    }

    public async Task<CommandResult> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var players = await _players.LoadAsync(ct);
        await _players.SaveAsync(players, ct);
        return CommandResult.Ok($"Saved {players.Count} players.");
    }
}
