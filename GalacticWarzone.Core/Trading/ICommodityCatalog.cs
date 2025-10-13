namespace GalacticWarzone.Core.Trading;

public interface ICommodityCatalog
{
    IReadOnlyCollection<Commodity> GetAll();
    Commodity GetById(string id);
}
