using System.Numerics;
using GalacticWarzone.Core;
using GalacticWarzone.Server.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class MovePlayerCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly Dictionary<int, Sector> _sectorsByNum;
    private readonly string _playersFile;
    private readonly PlayerViewBuilder _viewBuilder;

    public MovePlayerCommand(Dictionary<string, Player> players,
        Dictionary<int, Sector> sectorsByNum,
        string playersFile,
        PlayerViewBuilder viewBuilder)
    {
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _sectorsByNum = sectorsByNum ?? throw new ArgumentNullException(nameof(sectorsByNum));
        _playersFile = playersFile ?? throw new ArgumentNullException(nameof(playersFile));
        _viewBuilder = viewBuilder ?? throw new ArgumentNullException(nameof(viewBuilder));
    }

    public IResult Handle(string name, MoveReq req)
    {
        if (!_players.TryGetValue(name, out var p))
        {
            return Results.NotFound();
        }

        if (!_sectorsByNum.TryGetValue(p.Sector, out var cur))
        {
            return Results.NotFound(new { error = $"Sector #{p.Sector} not found." });
        }

        if (req is null)
        {
            return Results.BadRequest(new { error = "Request body is required." });
        }

        if (!cur.Links.Values.Contains(req.To))
        {
            return Results.BadRequest(new { error = $"Sector #{req.To} is not linked from #{p.Sector}." });
        }

        p.Sector = req.To;
        p.LastSeenUtc = DateTime.UtcNow;

        PlayerStorage.Save(_playersFile, _players);

        var view = _viewBuilder.ToPlayerView(p);
        return Results.Ok(view);
    }
}