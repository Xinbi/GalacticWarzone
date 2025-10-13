namespace GalacticWarzone.Core.Trading;

public sealed record MarketLine(
    string CommodityId,
    decimal Price,
    int Stock);
