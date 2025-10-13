using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Templates;
using GalacticWarzone.Core.Trading;
using GalacticWarzone.Server;
using GalacticWarzone.Core.Templates;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new() { Title = "Galactic Warzone API", Version = "v1" });
});

var app = builder.Build();
ShipTemplateLoader.LoadAll();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Galactic Warzone API v1");
    //c.RoutePrefix = string.Empty; // uncomment to serve UI at root "/"
});

const string GalaxyFile = "galaxy.json";
const string PlayersFile = "players.json";

// ---------- App state ----------
var galaxy = GalaxyGenerator.LoadOrGenerate(GalaxyFile, 2000);

var sectorsByNum = galaxy.Sectors.ToDictionary(s => s.SectorNumber);
var players = PlayerStorage.Load(PlayersFile);

var dataRoot = Path.Combine(AppContext.BaseDirectory, "data");
var commodityCatalog = new JsonCommodityCatalog(dataRoot);
var portRepository = new JsonPortRepository(dataRoot);
var pricingService = new SimplePricingService();
var tradeService = new TradeService(portRepository, commodityCatalog, pricingService);
var tradeStates = new Dictionary<string, PlayerState>(StringComparer.OrdinalIgnoreCase);

// --- Versioned route group for v1 ---
var api = app.MapGroup("/api/v1");

PlayerView ToPlayerView(Player player)
{
    var links = sectorsByNum[player.Sector].Links.Values.OrderBy(x => x).ToArray();
    EnsureShip(player);
    var summary = ShipMetrics.CreateSummary(player.Ship);
    return new PlayerView(player.Name, player.Sector, links, player.Credits, player.LastSeenUtc, summary);
}

PlayerStatusView ToPlayerStatusView(Player player)
{
    var links = sectorsByNum[player.Sector].Links.Values.OrderBy(x => x).ToArray();
    EnsureShip(player);
    var summary = ShipMetrics.CreateSummary(player.Ship);
    var loadout = ShipMetrics.GetInstalledModuleNames(player.Ship);
    return new PlayerStatusView(player.Name, player.Sector, links, player.Credits, player.LastSeenUtc, loadout, summary);
}

void EnsureShip(Player player)
{
    if (player.Ship is null)
    {
        player.Ship = ShipAssembler.CreateHull("Sidewinder Mk I");
    }
    else
    {
        player.Ship = ShipAssembler.RebuildFromInstalled(player.Ship);
    }

    ShipMetrics.UpdateDerivedProperties(player.Ship);
}

PlayerState GetOrCreateTradeState(Player player)
{
    if (!tradeStates.TryGetValue(player.Name, out var state))
    {
        state = new PlayerState
        {
            Name = player.Name,
            Credits = player.Credits,
            Sector = "sol"
        };
        tradeStates[player.Name] = state;
        tradeService.Dock(state, "alpha_prime");
    }
    else
    {
        state.Credits = player.Credits;
    }

    return state;
}

void SyncCredits(Player player, PlayerState trade)
{
    player.Credits = (int)trade.Credits;
}

// ---------- Minimal API ----------
app.MapGet("/api/v1/galaxy", () => new { sectors = galaxy.Sectors.Count, seed = galaxy.Seed });

app.MapGet("/api/v1/galaxy/dot", (bool dims) =>
{
    var dot = DotExporter.Build(galaxy, includeDimensionalEdges: dims);
    return Results.Text(dot, "text/vnd.graphviz");
});

app.MapPost("/api/v1/player/login", (LoginReq req) =>
{
    if (string.IsNullOrWhiteSpace(req.Name)) return Results.BadRequest("Name required.");
    if (!players.TryGetValue(req.Name, out var p))
    {
        p = new Player
        {
            Name = req.Name.Trim(),
            Sector = 1,
            Credits = 1000,
            LastSeenUtc = DateTime.UtcNow,
            Ship = ShipAssembler.CreateHull("Sidewinder Mk I")
        };
        players[p.Name] = p;
    }
    else
    {
        p.LastSeenUtc = DateTime.UtcNow;
        EnsureShip(p);
    }
    var trade = GetOrCreateTradeState(p);
    p.Credits = (int)trade.Credits;
    PlayerStorage.Save(PlayersFile, players);
    return Results.Ok(new PlayerLoginView(ToPlayerView(p), trade));
});

app.MapGet("/api/v1/player/{name}", (string name) =>
{
    if (!players.TryGetValue(name, out var p)) return Results.NotFound();
    return Results.Ok(ToPlayerView(p));
});

app.MapPost("/api/v1/player/{name}/move", (string name, MoveReq req) =>
{
    if (!players.TryGetValue(name, out var p)) return Results.NotFound();
    var cur = sectorsByNum[p.Sector];
    if (!cur.Links.Values.Contains(req.To))
        return Results.BadRequest(new { error = $"Sector #{req.To} is not linked from #{p.Sector}." });
    p.Sector = req.To;
    p.LastSeenUtc = DateTime.UtcNow;
    PlayerStorage.Save(PlayersFile, players);
    return Results.Ok(ToPlayerView(p));
});

app.MapGet("/api/v1/player/{name}/status", (string name) =>
{
    if (!players.TryGetValue(name, out var p)) return Results.NotFound();
    var trade = GetOrCreateTradeState(p);
    p.Credits = (int)trade.Credits;
    return Results.Ok(new PlayerStatusWithTrade(ToPlayerStatusView(p), trade));
});

// GET /api/v1/player/{name}/scan
app.MapGet("/api/v1/player/{name}/scan", (string name) =>
    {
        if (!players.TryGetValue(name, out var p)) return Results.NotFound();

        var cur = sectorsByNum[p.Sector];

        // Links as sorted array
        var links = cur.Links.Values.OrderBy(x => x).ToArray();

        // Who is here (exclude the caller)
        var here = players.Values
            .Where(pp => pp.Sector == p.Sector && !pp.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            .Select(pp => pp.Name)
            .OrderBy(n => n)
            .ToArray();

        // Who is in each adjacent sector
        var adjacent = new Dictionary<int, string[]>();
        foreach (var to in links)
        {
            var names = players.Values
                .Where(pp => pp.Sector == to)
                .Select(pp => pp.Name)
                .OrderBy(n => n)
                .ToArray();

            if (names.Length > 0)
                adjacent[to] = names;
        }

        var view = new ScanView(p.Sector, links, here, adjacent);
        return Results.Ok(view);
    })
    .WithName("Scan");

api.MapGet("/api/v1/ports/{portId}/market", (string portId) =>
{
    try
    {
        var market = tradeService.ListMarket(portId);
        return Results.Ok(market);
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
});

api.MapPost("/api/v1/trade/{playerName}/dock", (string playerName, DockRequest req) =>
{
    if (!players.TryGetValue(playerName, out var player)) return Results.NotFound();
    var trade = GetOrCreateTradeState(player);
    try
    {
        tradeService.Dock(trade, req.PortId);
        SyncCredits(player, trade);
        PlayerStorage.Save(PlayersFile, players);
        return Results.Ok(trade);
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentNullException or KeyNotFoundException)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

api.MapPost("/api/v1/trade/{playerName}/buy", (string playerName, TradeRequest req) =>
{
    if (!players.TryGetValue(playerName, out var player)) return Results.NotFound();
    var trade = GetOrCreateTradeState(player);
    try
    {
        tradeService.Buy(req.PortId, req.ItemId, req.Qty, trade);
        SyncCredits(player, trade);
        PlayerStorage.Save(PlayersFile, players);
        return Results.Ok(trade);
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentNullException or ArgumentOutOfRangeException or KeyNotFoundException)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

api.MapPost("/api/v1/trade/{playerName}/sell", (string playerName, TradeRequest req) =>
{
    if (!players.TryGetValue(playerName, out var player)) return Results.NotFound();
    var trade = GetOrCreateTradeState(player);
    try
    {
        tradeService.Sell(req.PortId, req.ItemId, req.Qty, trade);
        SyncCredits(player, trade);
        PlayerStorage.Save(PlayersFile, players);
        return Results.Ok(trade);
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentNullException or ArgumentOutOfRangeException or KeyNotFoundException)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

namespace GalacticWarzone.Server
{
    // ---------- DTOs ----------
    record LoginReq(string Name);

    record MoveReq(int To);
    record PlayerLoginView(PlayerView Player, PlayerState Trade);
    record PlayerStatusWithTrade(PlayerStatusView Status, PlayerState Trade);
    record DockRequest(string PortId);
    record TradeRequest(string PortId, string ItemId, int Qty);
}
