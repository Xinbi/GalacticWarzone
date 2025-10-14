namespace GalacticWarzone.Contracts;

public record PortLandingView(PortSummary Port, IReadOnlyList<MarketLineView> Market);

