using System.Net;
using System.Net.Http.Json;
using GalacticWarzone.Contracts;

namespace GalacticWarzone.Client.Commands;

[Command("dock", "d")]
public sealed class DockCommand : IClientCommand
{
    public string Name => "dock";
    public IEnumerable<string> Aliases => new []{"d"};
    public string Description => "Land at the local port (if present) and view market prices.";

    public bool CanHandle(string input)
        => input.Equals("dock", StringComparison.OrdinalIgnoreCase) ||
           input.Equals("d", StringComparison.OrdinalIgnoreCase);

    public async Task<bool> ExecuteAsync(CommandContext ctx, string input)
    {
        HttpResponseMessage resp;
        try
        {
            resp = await ctx.Http.PostAsync($"{ctx.BaseUrl}/player/{ctx.PlayerName}/dock", content: null);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Landing failed: {ex.Message}");
            return true;
        }

        if (resp.StatusCode == HttpStatusCode.NotFound)
        {
            Console.WriteLine("Unknown commander. Try logging in again.");
            return true;
        }

        if (!resp.IsSuccessStatusCode)
        {
            if (resp.StatusCode == HttpStatusCode.BadRequest)
            {
                try
                {
                    var payload = await resp.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                    if (payload is not null && payload.TryGetValue("error", out var msg) && !string.IsNullOrWhiteSpace(msg))
                    {
                        Console.WriteLine(msg);
                        return true;
                    }
                }
                catch
                {
                    // fall back to raw body
                }
            }

            var body = await resp.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(body))
            {
                Console.WriteLine(body.Trim());
            }
            else
            {
                Console.WriteLine("docking failed.");
            }
            return true;
        }

        var landing = await resp.Content.ReadFromJsonAsync<PortLandingView>();
        if (landing is null)
        {
            Console.WriteLine("Docking failed.");
            return true;
        }

        Console.WriteLine($"\nDocked at {landing.Port.Name} ({landing.Port.Specialty}).");
        if (landing.Market.Count > 0)
        {
            Console.WriteLine("Market prices:");
            foreach (var line in landing.Market)
            {
                Console.WriteLine($"  {line.Name} ({line.ItemId}) — {line.Stock} {line.Unit} @ {line.Price} cr");
            }
        }
        else
        {
            Console.WriteLine("The market currently has no listings.");
        }

        Console.WriteLine();
        return true;
    }
}
