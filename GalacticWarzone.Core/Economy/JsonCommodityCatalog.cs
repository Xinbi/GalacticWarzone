using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace GalacticWarzone.Core.Economy;

public sealed class JsonCommodityCatalog : ICommodityCatalog
{
    private readonly Dictionary<string, Commodity> _all;

    public JsonCommodityCatalog(string commoditiesPath)
    {
        var json = File.ReadAllText(commoditiesPath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var dict = JsonSerializer.Deserialize<Dictionary<string, CommodityDto>>(json, options) ?? new();
        _all = new Dictionary<string, Commodity>(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in dict)
        {
            _all[kv.Key] = new Commodity(kv.Key, kv.Value.displayName, kv.Value.basePrice, kv.Value.unit);
        }
    }

    public Commodity Get(string id) => _all[id];

    public IReadOnlyDictionary<string, Commodity> All => _all;

    private sealed class CommodityDto
    {
        public string displayName { get; set; } = string.Empty;
        public int basePrice { get; set; }
        public string unit { get; set; } = string.Empty;
    }
}
