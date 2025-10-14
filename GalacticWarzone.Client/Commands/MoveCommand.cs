using System.Net.Http.Json;
using GalacticWarzone.Contracts;

namespace GalacticWarzone.Client.Commands;

[Command("move")]
public sealed class MoveCommand : IClientCommand
{
    public string Name => "move";
    public IEnumerable<string> Aliases => Array.Empty<string>();
    public string Description => "Move to a linked sector by typing its number.";
    public bool CanHandle(string input) => int.TryParse(input, out _);

    public async Task<bool> ExecuteAsync(CommandContext ctx, string input)
    {
        if (!int.TryParse(input, out var to))
        {
            Console.WriteLine("Enter a sector number.");
            return true;
        }

        var resp = await ctx.Http.PostAsJsonAsync($"{ctx.BaseUrl}/player/{ctx.PlayerName}/move", new { To = to });
        if (!resp.IsSuccessStatusCode)
        {
            Console.WriteLine(await resp.Content.ReadAsStringAsync());
            return true;
        }

        var pv = await resp.Content.ReadFromJsonAsync<PlayerView>();
        if (pv is null) return true;

        Console.WriteLine($"\nYou are in sector #{pv.Sector}");
        if (pv.Port is not null)
        {
            Console.WriteLine($"Port: {pv.Port.Name} ({pv.Port.Specialty})");
        }
        Console.WriteLine("You can move to:");
        Console.WriteLine("  " + string.Join(", ", pv.Links));
        Console.WriteLine();
        return true;
    }
}