using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Core.Services;

public interface IPricingService
{
    int GetPrice(Commodity item, PortDef port, MarketLine line, int initialStock);
}