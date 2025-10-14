using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;
using GalacticWarzone.Core.Templates;
using GalacticWarzone.Server.Commands;
using GalacticWarzone.Server.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace GalacticWarzone.Core.Tests;

public sealed class ServerCommandTests : IAsyncLifetime
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

    public Task InitializeAsync()
    {
        Directory.CreateDirectory(_tempDir);
        ShipTemplateLoader.LoadAll();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }

        return Task.CompletedTask;
    }

    [Fact]
    public async Task Router_Routes_Known_Command()
    {
        using var provider = BuildServiceProvider(out var loggerProvider);
        var router = provider.GetRequiredService<CommandRouter>();
        var exit = await router.RouteAsync(new[] { "list-ports" }, CancellationToken.None);
        Assert.Equal(0, exit);
        Assert.Contains(loggerProvider.Messages, m => m.Contains("ports."));
    }

    [Fact]
    public async Task Router_Reports_Unknown_Command()
    {
        using var provider = BuildServiceProvider(out var loggerProvider);
        var router = provider.GetRequiredService<CommandRouter>();
        var exit = await router.RouteAsync(new[] { "unknown" }, CancellationToken.None);
        Assert.Equal(2, exit);
        Assert.Contains(loggerProvider.Messages, m => m.Contains("Unknown command"));
    }

    [Fact]
    public async Task Router_Prints_Help()
    {
        using var provider = BuildServiceProvider(out var loggerProvider);
        var router = provider.GetRequiredService<CommandRouter>();
        var exit = await router.RouteAsync(Array.Empty<string>(), CancellationToken.None);
        Assert.Equal(0, exit);
        Assert.Contains(loggerProvider.Messages, m => m.Contains("Server commands:"));
        Assert.Contains(loggerProvider.Messages, m => m.Contains("generate-galaxy"));
        Assert.Contains(loggerProvider.Messages, m => m.Contains("list-market"));
    }

    [Fact]
    public async Task GenerateGalaxyCommand_Creates_File()
    {
        var galaxyPath = Path.Combine(_tempDir, "galaxy.json");
        using var provider = BuildServiceProvider(out _, galaxyPath: galaxyPath);
        var command = provider.GetRequiredService<GenerateGalaxyCommand>();
        var ctx = CreateContext(provider, Array.Empty<string>());
        var result = await command.ExecuteAsync(ctx, CancellationToken.None);
        Assert.True(result.Success);
        Assert.True(File.Exists(galaxyPath));
    }

    [Fact]
    public async Task ListMarketCommand_Reports_Items()
    {
        using var provider = BuildServiceProvider(out var loggerProvider);
        var command = provider.GetRequiredService<ListMarketCommand>();
        var ctx = CreateContext(provider, new[] { "--port=alpha_prime" });
        var result = await command.ExecuteAsync(ctx, CancellationToken.None);
        Assert.True(result.Success);
        Assert.Contains(loggerProvider.Messages, m => m.Contains("alpha_prime", StringComparison.OrdinalIgnoreCase) || m.Contains("ore"));
    }

    [Fact]
    public async Task BuyCommand_Updates_Player()
    {
        var player = new Player
        {
            Name = "Tester",
            Credits = 10_000,
            Ship = ShipAssembler.CreateHull("Sidewinder Mk I"),
            Cargo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        };

        var players = new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase) { [player.Name] = player };
        var playersPath = Path.Combine(_tempDir, "players-buy.json");
        Directory.CreateDirectory(Path.GetDirectoryName(playersPath)!);
        PlayerStorage.Save(playersPath, players);

        using var provider = BuildServiceProvider(out _, playersPath: playersPath);
        var command = provider.GetRequiredService<BuyCommand>();
        var ctx = CreateContext(provider, new[] { "--player=Tester", "--port=alpha_prime", "--item=ore", "--qty=2" });
        var result = await command.ExecuteAsync(ctx, CancellationToken.None);
        Assert.True(result.Success);
        var updated = PlayerStorage.Load(playersPath);
        Assert.True(updated["Tester"].Cargo.TryGetValue("ore", out var qty) && qty >= 2);
        Assert.True(updated["Tester"].Credits < player.Credits);
    }

    [Fact]
    public async Task SellCommand_Updates_Player()
    {
        var player = new Player
        {
            Name = "Seller",
            Credits = 5_000,
            Ship = ShipAssembler.CreateHull("Sidewinder Mk I"),
            Cargo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                ["ore"] = 5
            }
        };

        var players = new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase) { [player.Name] = player };
        var playersPath = Path.Combine(_tempDir, "players-sell.json");
        Directory.CreateDirectory(Path.GetDirectoryName(playersPath)!);
        PlayerStorage.Save(playersPath, players);

        using var provider = BuildServiceProvider(out _, playersPath: playersPath);
        var command = provider.GetRequiredService<SellCommand>();
        var ctx = CreateContext(provider, new[] { "--player=Seller", "--port=alpha_prime", "--item=ore", "--qty=2" });
        var result = await command.ExecuteAsync(ctx, CancellationToken.None);
        Assert.True(result.Success);
        var updated = PlayerStorage.Load(playersPath);
        Assert.True(updated["Seller"].Cargo.TryGetValue("ore", out var qty) && qty <= 3);
        Assert.True(updated["Seller"].Credits > player.Credits);
    }

    [Fact]
    public async Task SaveGameCommand_Persists_Players()
    {
        var player = new Player
        {
            Name = "Saver",
            Credits = 1_000,
            Ship = ShipAssembler.CreateHull("Sidewinder Mk I"),
            Cargo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        };

        var players = new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase) { [player.Name] = player };
        var playersPath = Path.Combine(_tempDir, "players-save.json");
        Directory.CreateDirectory(Path.GetDirectoryName(playersPath)!);
        PlayerStorage.Save(playersPath, players);

        using var provider = BuildServiceProvider(out var loggerProvider, playersPath: playersPath);
        var command = provider.GetRequiredService<SaveGameCommand>();
        var ctx = CreateContext(provider, Array.Empty<string>());
        var result = await command.ExecuteAsync(ctx, CancellationToken.None);
        Assert.True(result.Success);
        Assert.Contains(loggerProvider.Messages, m => m.Contains("Saved") && m.Contains("players"));
    }

    private ServiceProvider BuildServiceProvider(out TestLoggerProvider loggerProvider, string? playersPath = null, string? galaxyPath = null)
    {
        var configValues = new Dictionary<string, string?>
        {
            ["server:playersFile"] = playersPath ?? Path.Combine(_tempDir, "players.json"),
            ["server:galaxyFile"] = galaxyPath ?? Path.Combine(_tempDir, "galaxy.json")
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        loggerProvider = new TestLoggerProvider();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddProvider(loggerProvider);
        });

        services.AddSingleton<ServerFileSystem>();
        services.AddSingleton<ICommodityCatalog>(_ => new JsonCommodityCatalog(GameDataLocator.CommoditiesFile));
        services.AddSingleton<IPortRepository>(_ => new JsonPortRepository(GameDataLocator.PortsDirectory));
        services.AddSingleton<IPricingService, SimplePricingService>();
        services.AddSingleton<ITradeService, TradeService>();
        services.AddSingleton<PortPlacementService>();
        services.AddSingleton<PlayerDataService>();

        services.Scan(scan => scan
            .FromAssemblyOf<ICommand>()
            .AddClasses(c => c.AssignableTo<ICommand>())
            .AsSelfWithInterfaces()
            .WithTransientLifetime());

        services.AddSingleton<CommandRouter>();

        return services.BuildServiceProvider();
    }

    private static CommandContext CreateContext(IServiceProvider provider, string[] args)
    {
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("CommandTest");
        return new CommandContext
        {
            Args = args,
            Services = provider,
            Logger = logger
        };
    }

    private sealed class TestLoggerProvider : ILoggerProvider
    {
        private readonly List<string> _messages = new();

        public IReadOnlyList<string> Messages => _messages;

        public ILogger CreateLogger(string categoryName) => new TestLogger(_messages);

        public void Dispose()
        {
        }

        private sealed class TestLogger : ILogger
        {
            private readonly List<string> _messages;

            public TestLogger(List<string> messages)
            {
                _messages = messages;
            }

            public IDisposable? BeginScope<TState>(TState state) => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                var message = formatter(state, exception);
                _messages.Add(message);
            }
        }
    }
}
