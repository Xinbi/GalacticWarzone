using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Server.Commands;

public sealed class ListMarketCommand : ICommand
{
    public string Name => "list-market";
    public string Description => "List market data for a port: list-market --port=<id>";

    private readonly IPortRepository _ports;
    private readonly ICommodityCatalog _catalog;
    private readonly ITradeService _trades;

    public ListMarketCommand(IPortRepository ports, ICommodityCatalog catalog, ITradeService trades)
    {
        _ports = ports;
        _catalog = catalog;
        _trades = trades;
    }

    public Task<CommandResult> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var portId = CommandOptionParser.GetOption(context.Args, "port");
        if (string.IsNullOrWhiteSpace(portId))
        {
            return Task.FromResult(CommandResult.Fail("Missing --port option."));
        }

        PortDef port;
        try
        {
            port = _ports.Get(portId);
        }
        catch (Exception ex)
        {
            return Task.FromResult(CommandResult.Fail(ex.Message));
        }

        foreach (var (itemId, price, stock) in _trades.ListMarket(port, _catalog))
        {
            var commodity = _catalog.Get(itemId);
            context.Logger.LogInformation("{Item,-10} stock={Stock,4} price={Price,6} ({Name})", itemId, stock, price, commodity.DisplayName);
        }

        return Task.FromResult(CommandResult.Ok());
    }
}
