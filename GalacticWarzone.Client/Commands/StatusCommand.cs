using System.Net.Http.Json;
using GalacticWarzone.Contracts;

namespace GalacticWarzone.Client.Commands;

[Command("status", "st")]
public sealed class StatusCommand : IClientCommand
{
    public string Name => "status";
    public IEnumerable<string> Aliases => new[] { "st" };
    public string Description => "Show your current sector and available exits.";

    public bool CanHandle(string input) =>
        input.Equals("status", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("st", StringComparison.OrdinalIgnoreCase);

    public async Task<bool> ExecuteAsync(CommandContext ctx, string input)
    {
        var resp = await ctx.Http.GetAsync($"{ctx.BaseUrl}/player/{ctx.PlayerName}");
        if (!resp.IsSuccessStatusCode)
        {
            Console.WriteLine("Status failed.");
            return true;
        }

        var pv = await resp.Content.ReadFromJsonAsync<PlayerView>();
        if (pv is null) return true;

        Console.WriteLine($"\nCommander {pv.Name}");
        Console.WriteLine($"You are in sector #{pv.Sector}");
        Console.WriteLine("You can move to:");
        Console.WriteLine("  " + string.Join(", ", pv.Links));
        Console.WriteLine();
        return true;
    }
}