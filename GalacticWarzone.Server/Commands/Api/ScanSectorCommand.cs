using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class ScanSectorCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly Dictionary<int, Sector> _sectorsByNum;
    private readonly Dictionary<int, PortSummary> _portSummariesBySector;

    public ScanSectorCommand(
        Dictionary<string, Player> players,
        Dictionary<int, Sector> sectorsByNum,
        Dictionary<int, PortSummary> portSummariesBySector)
    {
        _players = players;
        _sectorsByNum = sectorsByNum;
        _portSummariesBySector = portSummariesBySector;
    }

    public IResult Handle(string name)
    {
        if (!_players.TryGetValue(name, out var player))
        {
            return Results.NotFound();
        }

        var current = _sectorsByNum[player.Sector];
        var links = current.Links.Values.OrderBy(x => x).ToArray();

        var here = _players.Values
            .Where(p => p.Sector == player.Sector && !p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Name)
            .OrderBy(n => n)
            .ToArray();

        var adjacent = new Dictionary<int, string[]>();
        foreach (var to in links)
        {
            var names = _players.Values
                .Where(p => p.Sector == to)
                .Select(p => p.Name)
                .OrderBy(n => n)
                .ToArray();

            if (names.Length > 0)
            {
                adjacent[to] = names;
            }
        }

        var portSummary = GetPortSummary(player.Sector);
        var view = new ScanView(player.Sector, links, here, adjacent, portSummary);
        return Results.Ok(view);
    }

    private PortSummary? GetPortSummary(int sectorId) =>
        _portSummariesBySector.TryGetValue(sectorId, out var summary) ? summary : null;
}
