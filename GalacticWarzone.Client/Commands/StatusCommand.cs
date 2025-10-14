using System.Net.Http.Json;
using GalacticWarzone.Contracts;

namespace GalacticWarzone.Client.Commands;

[Command("status", "st")]
public sealed class StatusCommand : IClientCommand
{
    public string Name => "status";
    public IEnumerable<string> Aliases => new[] { "st" };
    public string Description => "Show your current status, including credits and ship loadout.";

    public bool CanHandle(string input) =>
        input.Equals("status", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("st", StringComparison.OrdinalIgnoreCase);

    public async Task<bool> ExecuteAsync(CommandContext ctx, string input)
    {
        var resp = await ctx.Http.GetAsync($"{ctx.BaseUrl}/player/{ctx.PlayerName}/status");
        if (!resp.IsSuccessStatusCode)
        {
            Console.WriteLine("Status failed.");
            return true;
        }

        var status = await resp.Content.ReadFromJsonAsync<PlayerStatusView>();
        if (status is null) return true;

        Console.WriteLine($"\nCommander {status.Name}");
        Console.WriteLine($"Sector #{status.Sector}");
        if (status.Port is not null)
        {
            Console.WriteLine($"Port: {status.Port.Name} ({status.Port.Specialty})");
        }
        Console.WriteLine($"Credits: {status.Credits}");
        Console.WriteLine($"Last seen (UTC): {status.LastSeenUtc:u}");
        Console.WriteLine("You can move to:");
        Console.WriteLine("  " + string.Join(", ", status.Links));
        Console.WriteLine("Ship loadout:");
        if (status.ShipLoadout.Length == 0)
        {
            Console.WriteLine("  (No equipment installed)");
        }
        else
        {
            foreach (var item in status.ShipLoadout)
            {
                Console.WriteLine($"  - {item}");
            }
        }

        if (status.Ship is not null)
        {
            Console.WriteLine("Ship summary:");
            Console.WriteLine($"  Class: {status.Ship.ClassName}");
            Console.WriteLine($"  Power: {status.Ship.PowerUsed}/{status.Ship.PowerCap}");
            Console.WriteLine($"  Cargo: {status.Ship.CargoUsed}/{status.Ship.CargoCapacity}");
            Console.WriteLine($"  Slots: {status.Ship.Hardpoints} hardpoints, {status.Ship.Utilities} utilities, {status.Ship.InternalsC1}×C1, {status.Ship.InternalsC2}×C2");
        }

        Console.WriteLine();
        return true;
    }
}
