using System;
using System.Collections.Generic;
using System.IO;
using GalacticWarzone;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Templates;
using GalacticWarzone.Server;
using GalacticWarzone.Server.Commands.Api;
using GalacticWarzone.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Xunit;

namespace GalacticWarzone.Server.Tests;

public sealed class ApiCommandTests : IDisposable
{
    private readonly string _playersFile;

    public ApiCommandTests()
    {
        ShipTemplateLoader.LoadAll(Path.Combine(AppContext.BaseDirectory, "GameData", "Ships"));
        _playersFile = Path.GetTempFileName();
    }

    [Fact]
    public void MovePlayer_ValidLink_UpdatesSector()
    {
        var players = CreatePlayersDictionary();
        var sectors = CreateSectorsWithLink(toSector: 2);
        var portSummaries = new Dictionary<int, PortSummary>();
        var factory = new PlayerViewFactory(sectors, portSummaries);
        var command = new MovePlayerCommand(players, sectors, _playersFile, factory);
        var request = new MoveReq(2);

        var result = command.Handle("Cmdr Shepard", request);

        var ok = Assert.IsType<Ok<PlayerView>>(result);
        Assert.Equal(2, players["Cmdr Shepard"].Sector);
        Assert.Equal(2, ok.Value.Sector);
    }

    [Fact]
    public void MovePlayer_InvalidLink_ReturnsBadRequest()
    {
        var players = CreatePlayersDictionary();
        var sectors = CreateSectorsWithLink(toSector: 2);
        var portSummaries = new Dictionary<int, PortSummary>();
        var factory = new PlayerViewFactory(sectors, portSummaries);
        var command = new MovePlayerCommand(players, sectors, _playersFile, factory);
        var request = new MoveReq(3);

        var result = command.Handle("Cmdr Shepard", request);

        Assert.IsType<BadRequest<object>>(result);
        Assert.Equal(1, players["Cmdr Shepard"].Sector);
    }

    [Fact]
    public void MovePlayer_MissingPlayer_ReturnsNotFound()
    {
        var players = CreatePlayersDictionary();
        var sectors = CreateSectorsWithLink(toSector: 2);
        var portSummaries = new Dictionary<int, PortSummary>();
        var factory = new PlayerViewFactory(sectors, portSummaries);
        var command = new MovePlayerCommand(players, sectors, _playersFile, factory);
        var request = new MoveReq(2);

        var result = command.Handle("Unknown", request);

        Assert.IsType<NotFound>(result);
    }

    private static Dictionary<string, Player> CreatePlayersDictionary()
    {
        var ship = ShipAssembler.CreateHull("Sidewinder Mk I");
        var player = new Player
        {
            Name = "Cmdr Shepard",
            Sector = 1,
            Credits = 1000,
            LastSeenUtc = DateTime.UtcNow,
            Ship = ship
        };

        return new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase)
        {
            [player.Name] = player
        };
    }

    private static Dictionary<int, Sector> CreateSectorsWithLink(int toSector)
    {
        return new Dictionary<int, Sector>
        {
            [1] = new()
            {
                SectorNumber = 1,
                Links = new Dictionary<Dir, int> { [Dir.Forward] = toSector }
            },
            [toSector] = new()
            {
                SectorNumber = toSector,
                Links = new Dictionary<Dir, int>()
            }
        };
    }

    public void Dispose()
    {
        if (File.Exists(_playersFile))
        {
            File.Delete(_playersFile);
        }
    }
}
