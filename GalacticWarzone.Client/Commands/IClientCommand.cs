namespace GalacticWarzone.Client.Commands;

public interface IClientCommand
{
    string Name { get; }                   // e.g., "scan"
    IEnumerable<string> Aliases { get; }   // e.g., ["s"]
    string Description { get; }            // help text one-liner
    bool CanHandle(string input);          // does this command want this input?
    Task<bool> ExecuteAsync(CommandContext ctx, string input); // return false to request exit
}