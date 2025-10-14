using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticWarzone.Core.Economy;

public sealed class TradeService : ITradeService
{
    private readonly IPricingService _pricing;
    private readonly IPortRepository _ports;
    private readonly Dictionary<string, int> _initials = new(StringComparer.OrdinalIgnoreCase);

    public TradeService(IPricingService pricing, IPortRepository ports)
    {
        _pricing = pricing;
        _ports = ports;

        foreach (var port in _ports.All())
        {
            foreach (var kv in port.Market.Lines)
            {
                _initials[$"{port.Id}:{kv.Key}"] = kv.Value.Stock;
            }
        }
    }

    public IEnumerable<(string itemId, int price, int stock)> ListMarket(PortDef port, ICommodityCatalog catalog)
    {
        foreach (var kv in port.Market.Lines)
        {
            var item = catalog.Get(kv.Key);
            var price = _pricing.GetPrice(item, port, kv.Value, GetInitialStock(port.Id, kv.Key, kv.Value.Stock));
            yield return (kv.Key, price, kv.Value.Stock);
        }
    }

    public void Buy(PortDef port, string itemId, int qty, Player player, ICommodityCatalog catalog)
    {
        if (qty <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(qty));
        }

        var line = port.Market.Lines[itemId];
        var price = _pricing.GetPrice(catalog.Get(itemId), port, line, GetInitialStock(port.Id, itemId, line.Stock));
        var total = price * qty;
        var used = player.Cargo.Values.Sum();
        if (player.Credits < total)
        {
            throw new InvalidOperationException("Insufficient credits");
        }

        if (used + qty > player.CargoHold)
        {
            throw new InvalidOperationException("Insufficient cargo space");
        }

        if (line.Stock < qty)
        {
            throw new InvalidOperationException("Insufficient port stock");
        }

        player.Credits -= total;
        player.Cargo[itemId] = player.Cargo.TryGetValue(itemId, out var have) ? have + qty : qty;
        port.Market.Lines[itemId] = line with { Stock = line.Stock - qty };
        _ports.Save(port);
    }

    public void Sell(PortDef port, string itemId, int qty, Player player, ICommodityCatalog catalog)
    {
        if (qty <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(qty));
        }

        if (!player.Cargo.TryGetValue(itemId, out var have) || have < qty)
        {
            throw new InvalidOperationException("Not enough cargo to sell");
        }

        var line = port.Market.Lines[itemId];
        var price = _pricing.GetPrice(catalog.Get(itemId), port, line, GetInitialStock(port.Id, itemId, line.Stock));
        var total = price * qty;

        player.Credits += total;
        player.Cargo[itemId] = have - qty;
        port.Market.Lines[itemId] = line with { Stock = line.Stock + qty };
        _ports.Save(port);
    }

    private int GetInitialStock(string portId, string itemId, int fallback)
    {
        return _initials.TryGetValue($"{portId}:{itemId}", out var value) ? value : fallback;
    }
}
