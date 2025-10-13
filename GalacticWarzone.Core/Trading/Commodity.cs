namespace GalacticWarzone.Core.Trading;

public sealed record Commodity(
    string Id,
    string Name,
    decimal BasePrice,
    int UnitSize,
    IReadOnlyCollection<string> Tags);
