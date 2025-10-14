using System.Text.Json;
using System.Text.Json.Serialization;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;
using GalacticWarzone.Server.Infrastructure;
using Microsoft.Extensions.Logging;

namespace GalacticWarzone.Server.Commands;

public sealed class GenerateGalaxyCommand : ICommand
{
    public string Name => "generate-galaxy";
    public string Description => "Generate a new galaxy and persist it";

    private readonly ServerFileSystem _files;
    private readonly PortPlacementService _placement;
    private readonly ILogger<GenerateGalaxyCommand> _logger;

    public GenerateGalaxyCommand(ServerFileSystem files, PortPlacementService placement, ILogger<GenerateGalaxyCommand> logger)
    {
        _files = files;
        _placement = placement;
        _logger = logger;
    }

    public async Task<CommandResult> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var args = context.Args;
        var output = CommandOptionParser.GetOption(args, "output") ?? _files.GalaxyFile;
        var sectorOption = CommandOptionParser.GetOption(args, "sectors");
        var seedOption = CommandOptionParser.GetOption(args, "seed");
        var force = CommandOptionParser.HasFlag(args, "force");

        if (!int.TryParse(sectorOption, out var targetSectors) || targetSectors <= 0)
        {
            targetSectors = 2000;
        }

        int? seedOverride = null;
        if (!string.IsNullOrWhiteSpace(seedOption))
        {
            if (!int.TryParse(seedOption, out var parsedSeed))
            {
                return CommandResult.Fail("Invalid --seed value. Expected an integer.");
            }

            seedOverride = parsedSeed;
        }

        var path = output;
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (File.Exists(path) && !force)
        {
            return CommandResult.Fail($"Galaxy file '{path}' already exists. Use --force to overwrite.");
        }

        ct.ThrowIfCancellationRequested();

        var seed = seedOverride ?? Environment.TickCount;
        var map = GalaxyGenerator.Generate(targetSectors, seed);
        var galaxy = new GalaxyData(seed, map.Values.ToList());

        var placementOptions = new PortPlacementOptions
        {
            PortDensity = 0.20,
            MinSectorIdAllowed = 18,
            MinGraphDistanceBetweenPorts = 3,
            RngSeed = 4242
        };

        _placement.GeneratePorts(galaxy, placementOptions);

        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, galaxy, jsonOptions, ct);
        await stream.FlushAsync(ct);

        _logger.LogInformation("Galaxy generated with {Count} sectors (seed {Seed}) at {Path}", galaxy.Sectors.Count, seed, path);
        return CommandResult.Ok();
    }
}
