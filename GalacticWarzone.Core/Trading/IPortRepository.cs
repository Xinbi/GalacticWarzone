namespace GalacticWarzone.Core.Trading;

public interface IPortRepository
{
    PortDef GetPort(string portId);
    IReadOnlyCollection<PortDef> GetAll();
    void Save(PortDef port);
}
