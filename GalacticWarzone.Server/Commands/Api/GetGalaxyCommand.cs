using GalacticWarzone.Core;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class GetGalaxyCommand
{
    private readonly Galaxy _galaxy;

    public GetGalaxyCommand(Galaxy galaxy)
    {
        _galaxy = galaxy;
    }

    public IResult Handle()
    {
        var result = new { sectors = _galaxy.Sectors.Count, seed = _galaxy.Seed };
        return Results.Ok(result);
    }
}
