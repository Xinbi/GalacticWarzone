namespace GalacticWarzone.Core.Ships;

public interface IShipCatalog
{
    bool TryGetShipSpec(string id, out ShipSpec spec);
}