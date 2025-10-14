using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Server.Commands;

public sealed class ListPortsCommand : ICommand
{
    public string Name => "list-ports";
    public string Description => "List known ports and their sectors";

    private readonly IPortRepository _ports;

    public ListPortsCommand(IPortRepository ports)
    {
        _ports = ports;
    }

    public Task<CommandResult> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var ports = _ports.All()
            .OrderBy(p => p.SectorId)
            .ThenBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var port in ports)
        {
            context.Logger.LogInformation("{Id,-20} sector={Sector,-6} specialty={Specialty}", port.Id, port.SectorId, port.Specialty);
        }

        return Task.FromResult(CommandResult.Ok($"{ports.Count} ports."));
    }
}
