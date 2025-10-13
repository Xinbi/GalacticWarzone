namespace GalacticWarzone.Core.Trading;

public sealed class SimplePricingService : IPricingService
{
    private static readonly IReadOnlyDictionary<string, decimal> SpecialtyDiscounts = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
    {
        ["mining"] = 0.85m,
        ["agri"] = 0.9m,
        ["hi_tech"] = 0.95m
    };

    public decimal GetPrice(PortDef port, Commodity commodity, int currentStock)
    {
        if (port is null)
        {
            throw new ArgumentNullException(nameof(port));
        }

        if (commodity is null)
        {
            throw new ArgumentNullException(nameof(commodity));
        }

        if (currentStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(currentStock));
        }

        var baseline = port.GetBaseline(commodity.Id);
        if (baseline <= 0)
        {
            baseline = Math.Max(currentStock, 1);
        }

        var pressure = baseline <= 0
            ? 1m
            : (decimal)baseline / Math.Max(currentStock, 1);
        pressure = Clamp(pressure, 0.5m, 2m);

        var specialtyMultiplier = GetSpecialtyMultiplier(port, commodity);
        var price = commodity.BasePrice * specialtyMultiplier * pressure;
        return decimal.Round(price, 0, MidpointRounding.AwayFromZero);
    }

    private static decimal GetSpecialtyMultiplier(PortDef port, Commodity commodity)
    {
        if (SpecialtyDiscounts.TryGetValue(port.Specialty, out var discount) &&
            commodity.Tags.Any(tag => string.Equals(tag, port.Specialty, StringComparison.OrdinalIgnoreCase)))
        {
            return discount;
        }

        return 1m;
    }

    private static decimal Clamp(decimal value, decimal min, decimal max)
    {
        if (value < min)
        {
            return min;
        }

        if (value > max)
        {
            return max;
        }

        return value;
    }
}
