using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace GalacticWarzone.Core.Economy;

public sealed class JsonPortRepository : IPortRepository
{
    private readonly string _portsDir;

    public JsonPortRepository(string portsDir)
    {
        _portsDir = portsDir;
        Directory.CreateDirectory(_portsDir);
    }

    public IEnumerable<PortDef> All()
        => Directory.EnumerateFiles(_portsDir, "*.port.json").Select(LoadFile);

    public PortDef Get(string portId)
    {
        var path = Path.Combine(_portsDir, $"{portId}.port.json");
        return LoadFile(path);
    }

    public void Save(PortDef port)
    {
        if (port.SectorId < 18)
        {
            throw new InvalidOperationException("Ports are not allowed in sectors 1–17");
        }

        var path = Path.Combine(_portsDir, $"{port.Id}.port.json");
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(path, JsonSerializer.Serialize(port, options));
    }

    private static PortDef LoadFile(string path)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var port = JsonSerializer.Deserialize<PortDef>(File.ReadAllText(path), options)!;
        if (port.SectorId < 18)
        {
            throw new InvalidOperationException($"Found illegal port in {path}… sectors 1–17 are reserved");
        }

        var normalizedLines = new Dictionary<string, MarketLine>(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in port.Market.Lines)
        {
            var line = kv.Value;
            if (string.IsNullOrWhiteSpace(line.ItemId))
            {
                line = line with { ItemId = kv.Key };
            }

            normalizedLines[kv.Key] = line;
        }

        var market = port.Market with { PortId = string.IsNullOrWhiteSpace(port.Market.PortId) ? port.Id : port.Market.PortId, Lines = normalizedLines };
        return port with { Market = market };
    }
}
