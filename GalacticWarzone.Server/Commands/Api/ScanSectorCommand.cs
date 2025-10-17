using GalacticWarzone.Contracts;
using GalacticWarzone.Core;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class ScanSectorCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly Dictionary<int, Sector> _sectorsByNum;
    private readonly Dictionary<int, PortSummary> _portSummariesBySector;

    public ScanSectorCommand(Dictionary<string, Player> players,
        Dictionary<int, Sector> sectorsByNum,
        Dictionary<int, PortSummary> portSummariesBySector)
    {
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _sectorsByNum = sectorsByNum ?? throw new ArgumentNullException(nameof(sectorsByNum));
        _portSummariesBySector = portSummariesBySector ?? throw new ArgumentNullException(nameof(portSummariesBySector));
    }

    public IResult Handle(string name)
    {
        if (!_players.TryGetValue(name, out var p))
        {
            return Results.NotFound();
        }

        if (!_sectorsByNum.TryGetValue(p.Sector, out var cur))
        {
            return Results.NotFound(new { error = $"Sector #{p.Sector} not found." });
        }

        var links = cur.Links.Values.OrderBy(x => x).ToArray();

        var here = _players.Values
            .Where(pp => pp.Sector == p.Sector && !pp.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            .Select(pp => pp.Name)
            .OrderBy(n => n)
            .ToArray();

        var adjacent = new Dictionary<int, string[]>();
        foreach (var to in links)
        {
            var names = _players.Values
                .Where(pp => pp.Sector == to)
                .Select(pp => pp.Name)
                .OrderBy(n => n)
                .ToArray();

            if (names.Length > 0)
            {
                adjacent[to] = names;
            }
        }

        _portSummariesBySector.TryGetValue(p.Sector, out var portSummary);

        var view = new ScanView(p.Sector, links, here, adjacent, portSummary);
        return Results.Ok(view);
    }
}