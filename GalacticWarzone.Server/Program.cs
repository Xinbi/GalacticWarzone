using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;
using GalacticWarzone.Core.Services;
using GalacticWarzone.Server;
using GalacticWarzone.Server.Commands.Api;
using GalacticWarzone.Server.Services;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new() { Title = "Galactic Warzone API", Version = "v1" });
});

var app = builder.Build();

// Keep your existing loader unless you decide to remove it later.
ShipTemplateLoader.LoadAll();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Galactic Warzone API v1");
    // c.RoutePrefix = string.Empty;
});

const string GalaxyFile = "galaxy.json";
const string PlayersFile = "players.json";

// ---------- App state (same data the lambdas used) ----------
var galaxy = GalaxyGenerator.LoadOrGenerate(GalaxyFile, 2000);

var sectorsByNum = galaxy.Sectors.ToDictionary(s => s.SectorNumber);
var players = PlayerStorage.Load(PlayersFile);

ICommodityCatalog commodityCatalog = new JsonCommodityCatalog(GameDataLocator.CommoditiesFile);
IPortRepository portRepository = new JsonPortRepository(GameDataLocator.PortsDirectory);
IPricingService pricingService = new SimplePricingService();
ITradeService tradeService = new TradeService(pricingService, portRepository);

var portSummariesBySector = portRepository.All()
    .GroupBy(p => p.SectorId)
    .ToDictionary(
        g => g.Key,
        g =>
        {
            var port = g.First();
            return new PortSummary(port.Id, port.Name, port.Specialty);
        });

// ---------- DI registration for shared state and services ----------
builder.Services.AddSingleton(galaxy);
builder.Services.AddSingleton(sectorsByNum);
builder.Services.AddSingleton(players);
builder.Services.AddSingleton(portSummariesBySector);
builder.Services.AddSingleton<string>(sp => PlayersFile);

builder.Services.AddSingleton(commodityCatalog);
builder.Services.AddSingleton(portRepository);
builder.Services.AddSingleton(pricingService);
builder.Services.AddSingleton(tradeService);

// Helper service to build PlayerView / PlayerStatusView exactly like before.
builder.Services.AddSingleton<PlayerViewBuilder>();

// ---------- Command classes ----------
builder.Services.AddScoped<GalaxySummaryCommand>();
builder.Services.AddScoped<GalaxyDotCommand>();
builder.Services.AddScoped<LoginCommand>();
builder.Services.AddScoped<GetPlayerCommand>();
builder.Services.AddScoped<PlayerStatusCommand>();
builder.Services.AddScoped<ScanSectorCommand>();
builder.Services.AddScoped<MovePlayerCommand>();
builder.Services.AddScoped<DockCommand>();

// --- Versioned route group for v1 (paths and parameter names unchanged) ---
var api = app.MapGroup("/api/v1");

// ---------- Route mapping (logic now inside command classes) ----------

// GET /api/v1/galaxy
api.MapGet("/galaxy",
    (GalaxySummaryCommand cmd) => cmd.Handle());

// GET /api/v1/galaxy/dot?dims={bool}
api.MapGet("/galaxy/dot",
    (GalaxyDotCommand cmd, bool dims) => cmd.Handle(dims));

// POST /api/v1/player/login
api.MapPost("/player/login",
    (LoginCommand cmd, LoginReq req) => cmd.Handle(req));

// GET /api/v1/player/{name}
api.MapGet("/player/{name}",
    (GetPlayerCommand cmd, string name) => cmd.Handle(name));

// GET /api/v1/player/{name}/status
api.MapGet("/player/{name}/status",
    (PlayerStatusCommand cmd, string name) => cmd.Handle(name));

// GET /api/v1/player/{name}/scan
api.MapGet("/player/{name}/scan",
    (ScanSectorCommand cmd, string name) => cmd.Handle(name))
   .WithName("Scan");

// POST /api/v1/player/{name}/move
api.MapPost("/player/{name}/move",
    (MovePlayerCommand cmd, string name, MoveReq req) => cmd.Handle(name, req));

// POST /api/v1/player/{name}/dock
api.MapPost("/player/{name}/dock",
    (DockCommand cmd, string name) => cmd.Handle(name));

app.Run();

namespace GalacticWarzone.Server
{
    // ---------- DTOs (unchanged) ----------
    public record LoginReq(string Name);
    public record MoveReq(int To);
}
