using System.Collections.Generic;

namespace GalacticWarzone.Core.Economy;

public sealed record PortMarket(string PortId, Dictionary<string, MarketLine> Lines);
