namespace GalacticWarzone.Core.Trading;

public interface IPricingService
{
    decimal GetPrice(PortDef port, Commodity commodity, int currentStock);
}
