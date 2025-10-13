namespace GalacticWarzone.Core.Trading;

public sealed class PortMarket
{
    public PortMarket(string portId, IReadOnlyCollection<MarketLine> lines)
    {
        PortId = portId;
        Lines = lines;
    }

    public string PortId { get; }
    public IReadOnlyCollection<MarketLine> Lines { get; }
}
