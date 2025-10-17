using System;
using System.Collections.Generic;
using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Core.Services;

public sealed class SimplePricingService : IPricingService
{
    private readonly Dictionary<string, Dictionary<string, double>> _specialties = new(StringComparer.OrdinalIgnoreCase)
    {
        ["mining"] = new(StringComparer.OrdinalIgnoreCase) { ["ore"] = 0.75, ["food"] = 1.20, ["tech"] = 1.10 },
        ["agri"] = new(StringComparer.OrdinalIgnoreCase) { ["food"] = 0.70, ["ore"] = 1.15, ["tech"] = 1.10 },
        ["hi_tech"] = new(StringComparer.OrdinalIgnoreCase) { ["tech"] = 0.75, ["ore"] = 1.15, ["food"] = 1.10 }
    };

    public int GetPrice(Commodity item, PortDef port, MarketLine line, int initialStock)
    {
        var baseP = item.BasePrice;
        var mult = 1.0;
        if (_specialties.TryGetValue(port.Specialty, out var map) && map.TryGetValue(item.Id, out var specialty))
        {
            mult = specialty;
        }

        var stockBaseline = Math.Max(1, initialStock);
        const double k = 0.5;
        var pressure = 1.0 + k * (stockBaseline - Math.Max(0, line.Stock)) / stockBaseline;
        pressure = Math.Clamp(pressure, 0.5, 2.0);
        var price = (int)Math.Round(baseP * mult * pressure);
        return Math.Max(1, price);
    }
}