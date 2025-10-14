using GalacticWarzone.Core.Economy;
using GalacticWarzone.Core.Templates;
using GalacticWarzone.Server.Commands;
using GalacticWarzone.Server.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

ShipTemplateLoader.LoadAll();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging(o => o.AddConsole());

builder.Services.AddSingleton<ServerFileSystem>();
builder.Services.AddSingleton<ICommodityCatalog>(_ => new JsonCommodityCatalog(GameDataLocator.CommoditiesFile));
builder.Services.AddSingleton<IPortRepository>(_ => new JsonPortRepository(GameDataLocator.PortsDirectory));
builder.Services.AddSingleton<IPricingService, SimplePricingService>();
builder.Services.AddSingleton<ITradeService, TradeService>();
builder.Services.AddSingleton<PortPlacementService>();
builder.Services.AddSingleton<PlayerDataService>();

builder.Services.Scan(scan => scan
    .FromAssemblyOf<ICommand>()
    .AddClasses(c => c.AssignableTo<ICommand>())
    .AsSelfWithInterfaces()
    .WithTransientLifetime());

builder.Services.AddSingleton<CommandRouter>();

var app = builder.Build();
var router = app.Services.GetRequiredService<CommandRouter>();

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

var exit = await router.RouteAsync(args, cts.Token);
return exit;
