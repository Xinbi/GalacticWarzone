using GalacticWarzone.Core;
using GalacticWarzone.Core.Ships;
using GalacticWarzone.Server;
using GalacticWarzone.Server.Services;

public sealed class LoginCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly string _playersFile;
    private readonly PlayerViewBuilder _viewBuilder;

    public LoginCommand(Dictionary<string, Player> players,
        string playersFile,
        PlayerViewBuilder viewBuilder)
    {
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _playersFile = playersFile ?? throw new ArgumentNullException(nameof(playersFile));
        _viewBuilder = viewBuilder ?? throw new ArgumentNullException(nameof(viewBuilder));
    }

    public IResult Handle(LoginReq req)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Name))
        {
            return Results.BadRequest("Name required.");
        }

        if (!_players.TryGetValue(req.Name, out var p))
        {
            p = new Player
            {
                Name = req.Name.Trim(),
                Sector = 1,
                Credits = 1000,
                LastSeenUtc = DateTime.UtcNow,
                Ship = ShipAssembler.Assemble("Sidewinder Mk I")
            };
            _players[p.Name] = p;
        }
        else
        {
            p.LastSeenUtc = DateTime.UtcNow;
            _viewBuilder.EnsureShip(p);
        }

        PlayerStorage.Save(_playersFile, _players);
        var view = _viewBuilder.ToPlayerView(p);
        return Results.Ok(view);
    }
}