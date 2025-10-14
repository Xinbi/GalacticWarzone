namespace GalacticWarzone.Core.Economy;

public interface IPricingService
{
    int GetPrice(Commodity item, PortDef port, MarketLine line, int initialStock);
}
