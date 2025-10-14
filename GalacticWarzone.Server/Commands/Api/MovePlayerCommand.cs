using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone.Core;
using GalacticWarzone.Server.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class MovePlayerCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly Dictionary<int, Sector> _sectorsByNum;
    private readonly string _playersFile;
    private readonly PlayerViewFactory _viewFactory;

    public MovePlayerCommand(
        Dictionary<string, Player> players,
        Dictionary<int, Sector> sectorsByNum,
        string playersFile,
        PlayerViewFactory viewFactory)
    {
        _players = players;
        _sectorsByNum = sectorsByNum;
        _playersFile = playersFile;
        _viewFactory = viewFactory;
    }

    public IResult Handle(string name, MoveReq req)
    {
        if (!_players.TryGetValue(name, out var player))
        {
            return Results.NotFound();
        }

        var current = _sectorsByNum[player.Sector];
        if (!current.Links.Values.Contains(req.To))
        {
            return Results.BadRequest(new { error = $"Sector #{req.To} is not linked from #{player.Sector}." });
        }

        player.Sector = req.To;
        player.LastSeenUtc = DateTime.UtcNow;
        PlayerStorage.Save(_playersFile, _players);

        var view = _viewFactory.Create(player);
        return Results.Ok(view);
    }
}
