namespace GalacticWarzone.Client.Commands;

[Command("help", "h", "?")]
public sealed class HelpCommand : IClientCommand
{
    public string Name => "help";
    public IEnumerable<string> Aliases => new[] { "h", "?" };
    public string Description => "Show available commands.";

    public bool CanHandle(string input)
        => input.Equals("help", StringComparison.OrdinalIgnoreCase)
           || input.Equals("h", StringComparison.OrdinalIgnoreCase)
           || input.Equals("?", StringComparison.OrdinalIgnoreCase);

    public Task<bool> ExecuteAsync(CommandContext ctx, string input)
    {
        // Discover commands via registry again to print (or inject the list at construction)
        var cmds = CommandRegistry.LoadAll();
        Console.WriteLine("\nCommands:");
        foreach (var c in cmds.OrderBy(c => c.Name))
        {
            var alias = string.Join(", ", c.Aliases);
            Console.WriteLine($"  {c.Name,-10} {(!string.IsNullOrEmpty(alias) ? $"({alias})" : "")} — {c.Description}");
        }
        Console.WriteLine("  <number>   — Move to a linked sector by number\n");
        return Task.FromResult(true);
    }
}