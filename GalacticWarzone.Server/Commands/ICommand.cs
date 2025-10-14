namespace GalacticWarzone.Server.Commands;

public interface ICommand
{
    string Name { get; }
    string Description { get; }
    Task<CommandResult> ExecuteAsync(CommandContext context, CancellationToken ct);
}
