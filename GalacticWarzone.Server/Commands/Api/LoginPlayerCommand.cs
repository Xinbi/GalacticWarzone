using System;
using System.Collections.Generic;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Templates;
using GalacticWarzone.Server.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class LoginPlayerCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly string _playersFile;
    private readonly PlayerViewFactory _viewFactory;

    public LoginPlayerCommand(
        Dictionary<string, Player> players,
        string playersFile,
        PlayerViewFactory viewFactory)
    {
        _players = players;
        _playersFile = playersFile;
        _viewFactory = viewFactory;
    }

    public IResult Handle(LoginReq req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
        {
            return Results.BadRequest("Name required.");
        }

        if (!_players.TryGetValue(req.Name, out var player))
        {
            player = new Player
            {
                Name = req.Name.Trim(),
                Sector = 1,
                Credits = 1000,
                LastSeenUtc = DateTime.UtcNow,
                Ship = ShipAssembler.CreateHull("Sidewinder Mk I")
            };
            _players[player.Name] = player;
        }
        else
        {
            player.LastSeenUtc = DateTime.UtcNow;
        }

        PlayerStorage.Save(_playersFile, _players);
        var view = _viewFactory.Create(player);
        return Results.Ok(view);
    }
}
