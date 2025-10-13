namespace GalacticWarzone.Core.Trading;

public sealed class TradeService : ITradeService
{
    private readonly IPortRepository _portRepository;
    private readonly ICommodityCatalog _catalog;
    private readonly IPricingService _pricingService;

    public TradeService(IPortRepository portRepository, ICommodityCatalog catalog, IPricingService pricingService)
    {
        _portRepository = portRepository ?? throw new ArgumentNullException(nameof(portRepository));
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _pricingService = pricingService ?? throw new ArgumentNullException(nameof(pricingService));
    }

    public void Dock(PlayerState player, string portId)
    {
        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        var port = _portRepository.GetPort(portId);
        if (!string.Equals(port.Sector, player.Sector, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Player sector '{player.Sector}' cannot access port '{portId}' in sector '{port.Sector}'");
        }

        player.Sector = port.Sector;
        player.DockedPortId = port.Id;
    }

    public PortMarket ListMarket(string portId)
    {
        var port = _portRepository.GetPort(portId);
        var commodityIds = new HashSet<string>(port.BaseStock.Keys, StringComparer.OrdinalIgnoreCase);
        foreach (var key in port.Stock.Keys)
        {
            commodityIds.Add(key);
        }

        var lines = commodityIds
            .Select(id =>
            {
                var commodity = _catalog.GetById(id);
                var stock = port.GetStock(id);
                var price = _pricingService.GetPrice(port, commodity, stock);
                return new MarketLine(id, price, stock);
            })
            .OrderBy(line => line.CommodityId, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new PortMarket(port.Id, lines);
    }

    public void Buy(string portId, string commodityId, int quantity, PlayerState player)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        var port = EnsurePlayerDocked(portId, player);
        var commodity = _catalog.GetById(commodityId);
        var availableStock = port.GetStock(commodityId);
        if (availableStock < quantity)
        {
            throw new InvalidOperationException($"Port '{portId}' does not have {quantity} units of '{commodityId}'");
        }

        var unitPrice = _pricingService.GetPrice(port, commodity, availableStock);
        var totalCost = unitPrice * quantity;
        if (player.Credits < totalCost)
        {
            throw new InvalidOperationException("Insufficient credits");
        }

        var currentLoad = CalculateCargoUsage(player);
        var requiredCapacity = commodity.UnitSize * quantity;
        if (currentLoad + requiredCapacity > player.CargoCapacity)
        {
            throw new InvalidOperationException("Insufficient cargo capacity");
        }

        player.Credits -= totalCost;
        player.AddCargo(commodityId, quantity);
        port.AdjustStock(commodityId, -quantity);
        _portRepository.Save(port);
    }

    public void Sell(string portId, string commodityId, int quantity, PlayerState player)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        var port = EnsurePlayerDocked(portId, player);
        var commodity = _catalog.GetById(commodityId);
        var ownedQuantity = player.GetCargo(commodityId);
        if (ownedQuantity < quantity)
        {
            throw new InvalidOperationException("Insufficient cargo to sell");
        }

        var unitPrice = _pricingService.GetPrice(port, commodity, port.GetStock(commodityId));
        var totalValue = unitPrice * quantity;

        player.Credits += totalValue;
        player.AddCargo(commodityId, -quantity);
        port.AdjustStock(commodityId, quantity);
        _portRepository.Save(port);
    }

    private PortDef EnsurePlayerDocked(string portId, PlayerState player)
    {
        if (!string.Equals(player.DockedPortId, portId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Player must dock before trading");
        }

        return _portRepository.GetPort(portId);
    }

    private int CalculateCargoUsage(PlayerState player)
    {
        var total = 0;
        foreach (var entry in player.Cargo)
        {
            var commodity = _catalog.GetById(entry.Key);
            total += commodity.UnitSize * entry.Value;
        }

        return total;
    }
}
