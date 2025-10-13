namespace GalacticWarzone.Core.Trading;

public sealed class PortDef
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Sector { get; init; } = string.Empty;
    public string Specialty { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, int> BaseStock { get; init; } = new Dictionary<string, int>();
    public IDictionary<string, int> Stock { get; init; } = new Dictionary<string, int>();

    public int GetStock(string commodityId)
    {
        return Stock.TryGetValue(commodityId, out var value) ? value : 0;
    }

    public int GetBaseline(string commodityId)
    {
        return BaseStock.TryGetValue(commodityId, out var value) ? value : 0;
    }

    public void AdjustStock(string commodityId, int delta)
    {
        var current = GetStock(commodityId);
        var updated = current + delta;
        if (updated < 0)
        {
            throw new InvalidOperationException($"Negative stock for {commodityId}");
        }

        Stock[commodityId] = updated;
    }
}
