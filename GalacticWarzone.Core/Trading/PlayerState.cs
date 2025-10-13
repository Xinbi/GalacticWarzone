namespace GalacticWarzone.Core.Trading;

public sealed class PlayerState
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; init; } = "Commander";
    public string Sector { get; set; } = "sol";
    public decimal Credits { get; set; } = 1000m;
    public int CargoCapacity { get; set; } = 20;
    public Dictionary<string, int> Cargo { get; } = new();
    public string? DockedPortId { get; set; } = null;

    public int CargoLoad => Cargo.Values.Sum();

    public int GetCargo(string commodityId)
    {
        return Cargo.TryGetValue(commodityId, out var value) ? value : 0;
    }

    public void AddCargo(string commodityId, int quantity)
    {
        if (quantity == 0)
        {
            return;
        }

        Cargo.TryGetValue(commodityId, out var current);
        var updated = current + quantity;
        if (updated < 0)
        {
            throw new InvalidOperationException("Cargo cannot be negative");
        }

        if (updated == 0)
        {
            Cargo.Remove(commodityId);
        }
        else
        {
            Cargo[commodityId] = updated;
        }
    }
}
