using System.Text.Json;
using System.Text.Json.Serialization;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core.Economy;
using GalacticWarzone.Core.Templates;

namespace GalacticWarzone.Core;

public static class GalaxyGenerator
{
    private static readonly Dictionary<Dir, Coord> Spatial = new()
    {
        { Dir.Left, new(-1, 0, 0, 0) },
        { Dir.Right, new(1, 0, 0, 0) },
        { Dir.Forward, new(0, 1, 0, 0) },
        { Dir.Back, new(0, -1, 0, 0) },
        { Dir.Up, new(0, 0, 1, 0) },
        { Dir.Down, new(0, 0, -1, 0) },

        { Dir.ForwardLeft,  new(-1,  1,  0, 0) },
        { Dir.BackLeft,     new(-1, -1,  0, 0) },
        { Dir.ForwardRight, new( 1,  1,  0, 0) },
        { Dir.BackRight,    new( 1, -1,  0, 0) },

        { Dir.UpLeft,       new(-1,  0,  1, 0) },
        { Dir.DownLeft,     new(-1,  0, -1, 0) },
        { Dir.UpRight,      new( 1,  0,  1, 0) },
        { Dir.DownRight,    new( 1,  0, -1, 0) },
    };



    private static readonly Dictionary<Dir, Dir> Reverse = new()
    {
        { Dir.Left, Dir.Right }, { Dir.Right, Dir.Left },
        { Dir.Forward, Dir.Back }, { Dir.Back, Dir.Forward },
        { Dir.Up, Dir.Down }, { Dir.Down, Dir.Up },

        { Dir.ForwardLeft, Dir.BackRight }, { Dir.BackRight, Dir.ForwardLeft },
        { Dir.BackLeft, Dir.ForwardRight }, { Dir.ForwardRight, Dir.BackLeft },
        { Dir.UpLeft, Dir.DownRight }, { Dir.DownRight, Dir.UpLeft },
        { Dir.DownLeft, Dir.UpRight }, { Dir.UpRight, Dir.DownLeft },

        { Dir.In, Dir.Out }, { Dir.Out, Dir.In }
    };


    private static readonly Dir[] FirstRingOrder = new[]
    {
        // 6 primary cardinals first
        Dir.Left,
        Dir.Right,
        Dir.Forward,
        Dir.Back,
        Dir.Up,
        Dir.Down,

        // 8 face diagonals (in a logical sweep)
        Dir.ForwardLeft,
        Dir.ForwardRight,
        Dir.BackLeft,
        Dir.BackRight,
        Dir.UpLeft,
        Dir.UpRight,
        Dir.DownLeft,
        Dir.DownRight,

        // Dimensional gates last
        Dir.In,
        Dir.Out
    };


    public static GalaxyData LoadOrGenerate(string filePath, int targetSectors = 128)
    {
        if (File.Exists(filePath))
        {
            Console.WriteLine($"Loading existing galaxy from {filePath}...");
            var json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<GalaxyData>(json);
            Console.WriteLine($"Loaded galaxy with {data?.Sectors.Count} sectors (seed {data?.Seed}).");
            EnsurePorts(data!);
            return data!;
        }

        int seed = Environment.TickCount;
        var map = Generate(targetSectors, seed);
        var dataNew = new GalaxyData(seed, new List<Sector>(map.Values));

        var opts = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        var jsonNew = JsonSerializer.Serialize(dataNew, opts);
        File.WriteAllText(filePath, jsonNew);
        Console.WriteLine($"Generated new galaxy with {map.Count} sectors. Seed = {seed}. Saved to {filePath}.");

        EnsurePorts(dataNew);
        return dataNew;
    }

    public static IReadOnlyDictionary<int, Sector> Generate(int targetSectors, int rngSeed)
    {
        var rng = new Random(rngSeed);
        var byNumber = new Dictionary<int, Sector>();
        var byCoord = new Dictionary<Coord, Sector>();

        int next = 1;
        var home = new Sector { SectorNumber = next++, Pos = new(0, 0, 0, 0) };
        byNumber[home.SectorNumber] = home;
        byCoord[home.Pos] = home;

        // First ring: 14 spatial neighbors
        foreach (var dir in FirstRingOrder)
        {
            if (byNumber.Count >= targetSectors) break;
            if (dir == Dir.In || dir == Dir.Out) continue;

            var pos = home.Pos + Spatial[dir];
            var n = Create(pos, ref next, byNumber, byCoord);
            Link(home, dir, n, Reverse[dir]);
        }

        // In/Out pockets
        if (byNumber.Count < targetSectors)
        {
            var inPos = new Coord(0, 0, 0, 1);
            var inSec = Create(inPos, ref next, byNumber, byCoord);
            LinkOneWay(home, Dir.In, inSec);
            LinkOneWay(inSec, Dir.Out, home);
        }
        if (byNumber.Count < targetSectors)
        {
            var outPos = new Coord(0, 0, 0, -1);
            var outSec = Create(outPos, ref next, byNumber, byCoord);
            LinkOneWay(home, Dir.Out, outSec);
            LinkOneWay(outSec, Dir.In, home);
        }

        // BFS expansion
        var frontier = new Queue<Sector>(byNumber.Values);
        var dirs = new List<Dir>(Spatial.Keys);
        Shuffle(dirs, rng);

        while (byNumber.Count < targetSectors && frontier.Count > 0)
        {
            var cur = frontier.Dequeue();
            foreach (var d in dirs)
            {
                if (byNumber.Count >= targetSectors) break;
                if (cur.Links.ContainsKey(d)) continue;

                var toPos = cur.Pos + Spatial[d];
                if (byCoord.TryGetValue(toPos, out var existing))
                {
                    Link(cur, d, existing, Reverse[d]);
                    continue;
                }
                var s = Create(toPos, ref next, byNumber, byCoord);
                Link(cur, d, s, Reverse[d]);
                frontier.Enqueue(s);
            }
        }

        return byNumber;
    }

    private static Sector Create(Coord pos, ref int next, IDictionary<int, Sector> byNumber, IDictionary<Coord, Sector> byCoord)
    {
        if (byCoord.TryGetValue(pos, out var existing))
            return existing;
        var s = new Sector { SectorNumber = next++, Pos = pos };
        byNumber[s.SectorNumber] = s;
        byCoord[pos] = s;
        return s;
    }

    private static void Link(Sector a, Dir dirA, Sector b, Dir dirB)
    {
        if (!a.Links.ContainsKey(dirA)) a.Links[dirA] = b.SectorNumber;
        if (!b.Links.ContainsKey(dirB)) b.Links[dirB] = a.SectorNumber;
    }

    private static void LinkOneWay(Sector from, Dir d, Sector to)
    {
        if (!from.Links.ContainsKey(d)) from.Links[d] = to.SectorNumber;
    }

    private static void Shuffle<T>(IList<T> list, Random rng)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private static void EnsurePorts(GalaxyData galaxy)
    {
        var catalog = new JsonCommodityCatalog(GameDataLocator.CommoditiesFile);
        var repo = new JsonPortRepository(GameDataLocator.PortsDirectory);
        var placement = new PortPlacementService(repo, catalog);
        var opts = new PortPlacementOptions
        {
            PortDensity = 0.20,
            MinSectorIdAllowed = 18,
            MinGraphDistanceBetweenPorts = 3,
            RngSeed = 4242
        };
        placement.GeneratePorts(galaxy, opts);
    }
}