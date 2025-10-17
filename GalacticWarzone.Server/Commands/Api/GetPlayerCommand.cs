using GalacticWarzone.Core;
using GalacticWarzone.Server.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class GetPlayerCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly PlayerViewBuilder _viewBuilder;

    public GetPlayerCommand(Dictionary<string, Player> players,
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

        var view = _viewBuilder.ToPlayerView(p);
        return Results.Ok(view);
    }
}