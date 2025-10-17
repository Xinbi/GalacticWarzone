using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Core.Services
{
    public interface ITradeService
    {
        MarketView ListMarket(PortDef port, ICommodityCatalog commodityCatalog);
    }
}
