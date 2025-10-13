using System.Text.Json;

namespace GalacticWarzone.Core.Trading;

public sealed class JsonPortRepository : IPortRepository
{
    private readonly string _portsDirectory;

    public JsonPortRepository(string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(dataDirectory))
        {
            throw new ArgumentException("Data directory is required", nameof(dataDirectory));
        }

        _portsDirectory = Path.Combine(dataDirectory, "ports");
        if (!Directory.Exists(_portsDirectory))
        {
            throw new DirectoryNotFoundException($"Ports directory not found: {_portsDirectory}");
        }
    }

    public IReadOnlyCollection<PortDef> GetAll()
    {
        return Directory.EnumerateFiles(_portsDirectory, "*.port.json")
            .Select(Load)
            .ToList();
    }

    public PortDef GetPort(string portId)
    {
        var match = Directory.EnumerateFiles(_portsDirectory, "*.port.json")
            .Select(path => (path, port: Load(path)))
            .FirstOrDefault(tuple => string.Equals(tuple.port.Id, portId, StringComparison.OrdinalIgnoreCase));

        if (match.port is null)
        {
            throw new KeyNotFoundException($"Port '{portId}' not found");
        }

        return match.port;
    }

    public void Save(PortDef port)
    {
        if (port is null)
        {
            throw new ArgumentNullException(nameof(port));
        }

        var path = Path.Combine(_portsDirectory, $"{port.Id}.port.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Cannot persist port '{port.Id}'", path);
        }

        var payload = new PortFile
        {
            SchemaVersion = 1,
            Id = port.Id,
            Name = port.Name,
            Sector = port.Sector,
            Specialty = port.Specialty,
            BaseStock = port.BaseStock.ToDictionary(kv => kv.Key, kv => kv.Value),
            Stock = port.Stock.ToDictionary(kv => kv.Key, kv => kv.Value)
        };

        var json = JsonSerializer.Serialize(payload, JsonOptions.Options);
        File.WriteAllText(path, json);
    }

    private PortDef Load(string path)
    {
        using var stream = File.OpenRead(path);
        var payload = JsonSerializer.Deserialize<PortFile>(stream, JsonOptions.Options)
            ?? throw new InvalidOperationException($"Failed to read port '{path}'");

        return new PortDef
        {
            Id = payload.Id,
            Name = payload.Name,
            Sector = payload.Sector,
            Specialty = payload.Specialty,
            BaseStock = payload.BaseStock ?? new Dictionary<string, int>(),
            Stock = (payload.Stock ?? new Dictionary<string, int>()).ToDictionary(kv => kv.Key, kv => kv.Value)
        };
    }

    private sealed class PortFile
    {
        public int SchemaVersion { get; set; }
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public Dictionary<string, int>? BaseStock { get; set; }
        public Dictionary<string, int>? Stock { get; set; }
    }
}
