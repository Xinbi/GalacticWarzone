using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Core.Services;

public class TradeService : ITradeService
{
    public TradeService(IPricingService pricingService, IPortRepository portRepository)
    {
        throw new NotImplementedException();
    }

    public MarketView ListMarket(PortDef port, ICommodityCatalog commodityCatalog)
    {
        throw new NotImplementedException();
    }
}