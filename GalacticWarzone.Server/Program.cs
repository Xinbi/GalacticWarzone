using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;
using GalacticWarzone.Core.Templates;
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

const string GalaxyFile = "galaxy.json";
const string PlayersFile = "players.json";

// ---------- App state ----------
var galaxy = GalaxyGenerator.LoadOrGenerate(GalaxyFile, 2000);

var sectorsByNum = galaxy.Sectors.ToDictionary(s => s.SectorNumber);
var players = PlayerStorage.Load(PlayersFile);

var commodityCatalog = new JsonCommodityCatalog(GameDataLocator.CommoditiesFile);
var portRepository = new JsonPortRepository(GameDataLocator.PortsDirectory);
var tradeService = new TradeService(new SimplePricingService(), portRepository);

var portSummariesBySector = portRepository.All()
    .GroupBy(p => p.SectorId)
    .ToDictionary(
        g => g.Key,
        g =>
        {
            var port = g.First();
            return new PortSummary(port.Id, port.Name, port.Specialty);
        });

builder.Services.AddSingleton(galaxy);
builder.Services.AddSingleton(sectorsByNum);
builder.Services.AddSingleton(players);
builder.Services.AddSingleton(portSummariesBySector);
builder.Services.AddSingleton<IPortRepository>(portRepository);
builder.Services.AddSingleton<ICommodityCatalog>(commodityCatalog);
builder.Services.AddSingleton(tradeService);
builder.Services.AddSingleton(PlayersFile);
builder.Services.AddScoped<PlayerViewFactory>();
builder.Services.AddScoped<GetGalaxyCommand>();
builder.Services.AddScoped<GetGalaxyDotCommand>();
builder.Services.AddScoped<LoginPlayerCommand>();
builder.Services.AddScoped<GetPlayerCommand>();
builder.Services.AddScoped<MovePlayerCommand>();
builder.Services.AddScoped<GetPlayerStatusCommand>();
builder.Services.AddScoped<ScanSectorCommand>();
builder.Services.AddScoped<DockCommand>();

var app = builder.Build();
ShipTemplateLoader.LoadAll();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Galactic Warzone API v1");
    //c.RoutePrefix = string.Empty; // uncomment to serve UI at root "/"
});

// ---------- Minimal API ----------
app.MapGet("/api/v1/galaxy", (GetGalaxyCommand cmd) => cmd.Handle());

app.MapGet("/api/v1/galaxy/dot", (GetGalaxyDotCommand cmd, bool dims) => cmd.Handle(dims));

app.MapPost("/api/v1/player/login", (LoginPlayerCommand cmd, LoginReq req) => cmd.Handle(req));

app.MapGet("/api/v1/player/{name}", (GetPlayerCommand cmd, string name) => cmd.Handle(name));

app.MapPost("/api/v1/player/{name}/move", (MovePlayerCommand cmd, string name, MoveReq req) => cmd.Handle(name, req));

app.MapGet("/api/v1/player/{name}/status", (GetPlayerStatusCommand cmd, string name) => cmd.Handle(name));

app.MapGet("/api/v1/player/{name}/scan", (ScanSectorCommand cmd, string name) => cmd.Handle(name))
    .WithName("Scan");

app.MapPost("/api/v1/player/{name}/dock", (DockCommand cmd, string name) => cmd.Handle(name));

app.Run();

namespace GalacticWarzone.Server
{
    // ---------- DTOs ----------
    public record LoginReq(string Name);

    public record MoveReq(int To);
}
