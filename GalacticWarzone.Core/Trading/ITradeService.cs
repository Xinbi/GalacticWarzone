namespace GalacticWarzone.Core.Trading;

public interface ITradeService
{
    void Dock(PlayerState player, string portId);
    PortMarket ListMarket(string portId);
    void Buy(string portId, string commodityId, int quantity, PlayerState player);
    void Sell(string portId, string commodityId, int quantity, PlayerState player);
}
