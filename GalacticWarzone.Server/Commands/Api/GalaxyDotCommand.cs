using GalacticWarzone.Core;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class GalaxyDotCommand
{
    private readonly GalaxyData _galaxy;

    public GalaxyDotCommand(GalaxyData galaxy)
    {
        _galaxy = galaxy ?? throw new ArgumentNullException(nameof(galaxy));
    }

    public IResult Handle(bool dims)
    {
        var dot = DotExporter.Build(_galaxy, includeDimensionalEdges: dims);
        return Results.Text(dot, "text/vnd.graphviz");
    }
}