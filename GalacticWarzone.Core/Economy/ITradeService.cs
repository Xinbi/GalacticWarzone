using System.Collections.Generic;

namespace GalacticWarzone.Core.Economy;

public interface ITradeService
{
    IEnumerable<(string itemId, int price, int stock)> ListMarket(PortDef port, ICommodityCatalog catalog);
    void Buy(PortDef port, string itemId, int qty, Player player, ICommodityCatalog catalog);
    void Sell(PortDef port, string itemId, int qty, Player player, ICommodityCatalog catalog);
}
