using System;
using GalacticWarzone.Core;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class GalaxySummaryCommand
{
    private readonly GalaxyData _galaxy;

    public GalaxySummaryCommand(GalaxyData galaxy)
    {
        _galaxy = galaxy ?? throw new ArgumentNullException(nameof(galaxy));
    }

    public IResult Handle()
    {
        var view = new
        {
            sectors = _galaxy.Sectors.Count,
            seed = _galaxy.Seed
        };
        return Results.Ok(view);
    }
}