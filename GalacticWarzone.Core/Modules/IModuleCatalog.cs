using GalacticWarzone.Core.Ships;

namespace GalacticWarzone.Core.Modules;

public interface IModuleCatalog
{
    bool TryGetShipSpec(string id, out ShipSpec spec);
    bool TryGetModule(string id, out ModuleSpecBase module);
}