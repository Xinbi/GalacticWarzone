using System.Text.Json;

namespace GalacticWarzone.Core.Trading;

public sealed class JsonCommodityCatalog : ICommodityCatalog
{
    private readonly IReadOnlyDictionary<string, Commodity> _commodities;

    public JsonCommodityCatalog(string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(dataDirectory))
        {
            throw new ArgumentException("Data directory is required", nameof(dataDirectory));
        }

        var path = Path.Combine(dataDirectory, "commodities.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Commodity catalog not found", path);
        }

        using var stream = File.OpenRead(path);
        var payload = JsonSerializer.Deserialize<CommodityFile>(stream, JsonOptions.Options)
            ?? throw new InvalidOperationException("Failed to read commodity catalog");

        if (payload.Commodities is null)
        {
            throw new InvalidOperationException("Commodity catalog is empty");
        }

        _commodities = payload.Commodities
            .ToDictionary(c => c.Id, c => new Commodity(c.Id, c.Name, c.BasePrice, c.UnitSize, c.Tags), StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<Commodity> GetAll() => _commodities.Values.ToList();

    public Commodity GetById(string id)
    {
        if (!_commodities.TryGetValue(id, out var commodity))
        {
            throw new KeyNotFoundException($"Unknown commodity '{id}'");
        }

        return commodity;
    }

    private sealed record CommodityFile(IReadOnlyList<CommodityDto>? Commodities);

    private sealed record CommodityDto(string Id, string Name, decimal BasePrice, int UnitSize, IReadOnlyList<string> Tags);
}
