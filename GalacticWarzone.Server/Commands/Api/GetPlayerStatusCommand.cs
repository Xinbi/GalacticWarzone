using System.Collections.Generic;
using GalacticWarzone.Core;
using GalacticWarzone.Server.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class GetPlayerStatusCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly PlayerViewFactory _viewFactory;

    public GetPlayerStatusCommand(Dictionary<string, Player> players, PlayerViewFactory viewFactory)
    {
        _players = players;
        _viewFactory = viewFactory;
    }

    public IResult Handle(string name)
    {
        if (!_players.TryGetValue(name, out var player))
        {
            return Results.NotFound();
        }

        var status = _viewFactory.CreateStatus(player);
        return Results.Ok(status);
    }
}
