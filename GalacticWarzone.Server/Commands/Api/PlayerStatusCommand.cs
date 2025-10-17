using System.Numerics;
using GalacticWarzone.Core;
using GalacticWarzone.Server.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class PlayerStatusCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly PlayerViewBuilder _viewBuilder;

    public PlayerStatusCommand(Dictionary<string, Player> players,
        PlayerViewBuilder viewBuilder)
    {
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _viewBuilder = viewBuilder ?? throw new ArgumentNullException(nameof(viewBuilder));
    }

    public IResult Handle(string name)
    {
        if (!_players.TryGetValue(name, out var p))
        {
            return Results.NotFound();
        }

        var view = _viewBuilder.ToPlayerStatusView(p);
        return Results.Ok(view);
    }
}