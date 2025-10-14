using System.Collections.Generic;
using GalacticWarzone.Core;
using GalacticWarzone.Server.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class GetPlayerCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly PlayerViewFactory _viewFactory;

    public GetPlayerCommand(Dictionary<string, Player> players, PlayerViewFactory viewFactory)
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

        var view = _viewFactory.Create(player);
        return Results.Ok(view);
    }
}
