using GalacticWarzone.Core;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class GetGalaxyDotCommand
{
    private readonly Galaxy _galaxy;

    public GetGalaxyDotCommand(Galaxy galaxy)
    {
        _galaxy = galaxy;
    }

    public IResult Handle(bool includeDimensionalEdges)
    {
        var dot = DotExporter.Build(_galaxy, includeDimensionalEdges);
        return Results.Text(dot, "text/vnd.graphviz");
    }
}
