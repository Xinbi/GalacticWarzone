using System.Net.Http.Json;
using GalacticWarzone.Contracts;

namespace GalacticWarzone.Client.Commands;

[Command("scan", "s")]
public sealed class ScanCommand : IClientCommand
{
    public string Name => "scan";
    public IEnumerable<string> Aliases => new[] { "s" };
    public string Description => "Show current sector, exits, and nearby players.";

    public bool CanHandle(string input)
        => input.Equals("scan", StringComparison.OrdinalIgnoreCase)
           || input.Equals("s", StringComparison.OrdinalIgnoreCase);

    public async Task<bool> ExecuteAsync(CommandContext ctx, string input)
    {
        var resp = await ctx.Http.GetAsync($"{ctx.BaseUrl}/player/{ctx.PlayerName}/scan");
        if (!resp.IsSuccessStatusCode)
        {
            Console.WriteLine("Scan failed.");
            return true;
        }
        var scan = await resp.Content.ReadFromJsonAsync<ScanView>();
        if (scan is null) return true;

        Console.WriteLine($"\nYou are in sector #{scan.Sector}");
        Console.WriteLine("You can move to:");
        Console.WriteLine("  " + string.Join(", ", scan.Links));

        if (scan.Port is not null)
        {
            Console.WriteLine($"Port present: {scan.Port.Name} [{scan.Port.Specialty}]");
            Console.WriteLine("Type 'land' to dock and view the market.");
        }

        if (scan.Here?.Length > 0) Console.WriteLine($"Also here: {string.Join(", ", scan.Here)}");
        if (scan.Adjacent is { Count: > 0 })
        {
            Console.WriteLine("Nearby sectors with players:");
            foreach (var kv in scan.Adjacent.OrderBy(k => k.Key))
                Console.WriteLine($"  #{kv.Key}: {string.Join(", ", kv.Value)}");
        }
        Console.WriteLine();
        return true;
    }
}