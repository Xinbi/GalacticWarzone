namespace GalacticWarzone.Client.Commands;

[Command("quit", "q", "exit")]
public sealed class QuitCommand : IClientCommand
{
    public string Name => "quit";
    public IEnumerable<string> Aliases => new[] { "q", "exit" };
    public string Description => "Exit the client.";

    public bool CanHandle(string input)
        => string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase)
           || string.Equals(input, "q", StringComparison.OrdinalIgnoreCase)
           || string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase);

    public Task<bool> ExecuteAsync(CommandContext ctx, string input)
    {
        Console.WriteLine("Exiting. Bye!");
        return Task.FromResult(false); // signal main loop to stop
    }
}