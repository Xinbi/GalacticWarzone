using System.Collections.Generic;

namespace GalacticWarzone.Core.Economy;

public interface IPortRepository
{
    IEnumerable<PortDef> All();
    PortDef Get(string portId);
    void Save(PortDef port);
}
