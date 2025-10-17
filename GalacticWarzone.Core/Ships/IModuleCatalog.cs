using GalacticWarzone.Core.Modules;

namespace GalacticWarzone.Core.Ships;

public interface IModuleCatalog
{
    bool TryGetModule(string id, out ModuleSpecBase module);
}