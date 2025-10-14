using System.Net.Http.Json;
using GalacticWarzone.Client;
using GalacticWarzone.Contracts;

// config
const string BaseUrl = "http://localhost:5080/api/v1";

Console.Write("Enter your commander name: ");
var name = (Console.ReadLine() ?? "Player").Trim();

using var http = new HttpClient();

// login once
var loginResp = await http.PostAsJsonAsync($"{BaseUrl}/player/login", new { Name = name });
if (!loginResp.IsSuccessStatusCode) { Console.WriteLine("Login failed."); return; }

var pv = await loginResp.Content.ReadFromJsonAsync<PlayerView>();
Console.WriteLine($"\nYou are in sector #{pv!.Sector}");
if (pv.Port is not null)
{
    Console.WriteLine($"Port: {pv.Port.Name} ({pv.Port.Specialty})");
}
Console.WriteLine($"Credits: {pv.Credits}");
Console.WriteLine($"Last seen (UTC): {pv.LastSeenUtc:u}");
Console.WriteLine("You can move to:");
Console.WriteLine("  " + string.Join(", ", pv.Links));
Console.WriteLine();

var ctx = new CommandContext(http, BaseUrl, name);
var commands = CommandRegistry.LoadAll();

Console.WriteLine("Type a sector number, 'scan', 'help', or 'quit'.");
while (true)
{
    Console.Write("> ");
    var input = (Console.ReadLine() ?? "").Trim();
    if (string.IsNullOrWhiteSpace(input)) continue;

    var cmd = CommandRegistry.Resolve(commands, input);
    if (cmd is null)
    {
        Console.WriteLine("Unknown command. Try 'help'.");
        continue;
    }

    var keepGoing = await cmd.ExecuteAsync(ctx, input);
    if (!keepGoing) break;
}