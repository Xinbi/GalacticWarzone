using System.Collections.Generic;

namespace GalacticWarzone.Core.Economy;

public interface ICommodityCatalog
{
    Commodity Get(string id);
    IReadOnlyDictionary<string, Commodity> All { get; }
}
