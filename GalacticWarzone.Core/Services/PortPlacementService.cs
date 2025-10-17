using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Core.Services;

public sealed class PortPlacementService
{
    private readonly IPortRepository _repo;
    private readonly ICommodityCatalog _catalog;

    public PortPlacementService(IPortRepository repo, ICommodityCatalog catalog)
    {
        _repo = repo;
        _catalog = catalog;
    }

    public IReadOnlyList<PortDef> GeneratePorts(GalaxyData galaxy, PortPlacementOptions opts)
    {
        var sectorsById = galaxy.Sectors.ToDictionary(s => s.SectorNumber);
        var adjacency = galaxy.Sectors.ToDictionary(s => s.SectorNumber, s => s.Links.Values.ToList());

        var candidates = galaxy.Sectors
            .Where(s => s.SectorNumber >= opts.MinSectorIdAllowed && s.Links.Count > 0)
            .ToList();

        var target = (int)Math.Round(candidates.Count * opts.PortDensity);
        if (opts.MaxPorts is int max)
        {
            target = Math.Min(target, max);
        }

        var existing = _repo.All().ToList();
        target = Math.Max(target, existing.Count);

        var chosenSectors = existing
            .Select(p => sectorsById.TryGetValue(p.SectorId, out var sector) ? sector : null)
            .Where(s => s is not null)
            .Cast<Sector>()
            .ToList();

        var chosenPorts = new List<PortDef>(existing);
        if (chosenPorts.Count >= target)
        {
            return chosenPorts;
        }

        var existingSectors = new HashSet<int>(chosenSectors.Select(s => s.SectorNumber));
        var rng = new Random(opts.RngSeed);
        var available = candidates
            .Where(s => !existingSectors.Contains(s.SectorNumber))
            .OrderBy(_ => rng.Next())
            .ToList();

        var specialties = new[] { "mining", "agri", "hi_tech" };
        var newPorts = new List<PortDef>();
        foreach (var sector in available)
        {
            if (chosenPorts.Count + newPorts.Count >= target)
            {
                break;
            }

            if (!IsFarEnough(sector.SectorNumber, chosenSectors, adjacency, opts.MinGraphDistanceBetweenPorts))
            {
                continue;
            }

            var specialty = specialties[(chosenPorts.Count + newPorts.Count) % specialties.Length];
            var portId = $"port_{sector.SectorNumber}";
            var market = new PortMarket(portId, CreateDefaultMarket(specialty));
            var name = $"Station {sector.SectorNumber}";
            var port = new PortDef(portId, name, sector.SectorNumber, specialty, market);
            _repo.Save(port);
            newPorts.Add(port);
            chosenSectors.Add(sector);
        }

        return existing.Concat(newPorts).ToList();
    }

    private static bool IsFarEnough(int candidateId, IEnumerable<Sector> chosen, Dictionary<int, List<int>> adjacency, int minDistance)
    {
        if (minDistance <= 1)
        {
            return true;
        }

        foreach (var sector in chosen)
        {
            var distance = GraphDistance(candidateId, sector.SectorNumber, adjacency, minDistance);
            if (distance < minDistance)
            {
                return false;
            }
        }

        return true;
    }

    private static int GraphDistance(int start, int target, Dictionary<int, List<int>> adjacency, int maxDepth)
    {
        if (start == target)
        {
            return 0;
        }

        var queue = new Queue<(int sector, int depth)>();
        var seen = new HashSet<int> { start };
        queue.Enqueue((start, 0));

        while (queue.Count > 0)
        {
            var (sector, depth) = queue.Dequeue();
            if (depth >= maxDepth)
            {
                continue;
            }

            if (!adjacency.TryGetValue(sector, out var neighbors))
            {
                continue;
            }

            foreach (var neighbor in neighbors)
            {
                if (!seen.Add(neighbor))
                {
                    continue;
                }

                if (neighbor == target)
                {
                    return depth + 1;
                }

                queue.Enqueue((neighbor, depth + 1));
            }
        }

        return int.MaxValue;
    }

    private Dictionary<string, MarketLine> CreateDefaultMarket(string specialty)
    {
        var lines = new Dictionary<string, MarketLine>(StringComparer.OrdinalIgnoreCase);
        foreach (var commodity in _catalog.All.Values)
        {
            var stock = GetBaselineStock(commodity.Id, specialty);
            lines[commodity.Id] = new MarketLine(commodity.Id, stock, null);
        }

        return lines;
    }

    private static int GetBaselineStock(string commodityId, string specialty)
    {
        if (commodityId.Equals("ore", StringComparison.OrdinalIgnoreCase))
        {
            return specialty.Equals("mining", StringComparison.OrdinalIgnoreCase) ? 600 : 250;
        }

        if (commodityId.Equals("food", StringComparison.OrdinalIgnoreCase))
        {
            return specialty.Equals("agri", StringComparison.OrdinalIgnoreCase) ? 600 : 250;
        }

        if (commodityId.Equals("tech", StringComparison.OrdinalIgnoreCase))
        {
            return specialty.Equals("hi_tech", StringComparison.OrdinalIgnoreCase) ? 300 : 120;
        }

        return 250;
    }
}
