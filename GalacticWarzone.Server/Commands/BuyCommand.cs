using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;
using GalacticWarzone.Server.Infrastructure;

namespace GalacticWarzone.Server.Commands;

public sealed class BuyCommand : ICommand
{
    public string Name => "buy";
    public string Description => "Buy commodities for a player: buy --player=<name> --port=<id> --item=<id> --qty=<n>";

    private readonly IPortRepository _ports;
    private readonly ICommodityCatalog _catalog;
    private readonly ITradeService _trades;
    private readonly PlayerDataService _players;

    public BuyCommand(IPortRepository ports, ICommodityCatalog catalog, ITradeService trades, PlayerDataService players)
    {
        _ports = ports;
        _catalog = catalog;
        _trades = trades;
        _players = players;
    }

    public async Task<CommandResult> ExecuteAsync(CommandContext context, CancellationToken ct)
    {
        var playerName = CommandOptionParser.GetOption(context.Args, "player");
        var portId = CommandOptionParser.GetOption(context.Args, "port");
        var itemId = CommandOptionParser.GetOption(context.Args, "item");
        var qtyOption = CommandOptionParser.GetOption(context.Args, "qty");

        if (string.IsNullOrWhiteSpace(playerName) || string.IsNullOrWhiteSpace(portId) || string.IsNullOrWhiteSpace(itemId) || string.IsNullOrWhiteSpace(qtyOption))
        {
            return CommandResult.Fail("Missing required options. Usage: buy --player=<name> --port=<id> --item=<id> --qty=<n>.");
        }

        if (!int.TryParse(qtyOption, out var qty) || qty <= 0)
        {
            return CommandResult.Fail("Quantity must be a positive integer.");
        }

        var players = await _players.LoadAsync(ct);
        if (!players.TryGetValue(playerName, out var player))
        {
            return CommandResult.Fail($"Player '{playerName}' not found.");
        }

        PortDef port;
        try
        {
            port = _ports.Get(portId);
        }
        catch (Exception ex)
        {
            return CommandResult.Fail(ex.Message);
        }

        try
        {
            _trades.Buy(port, itemId, qty, player, _catalog);
        }
        catch (Exception ex)
        {
            return CommandResult.Fail(ex.Message);
        }

        players[player.Name] = player;
        await _players.SaveAsync(players, ct);
        context.Logger.LogInformation("{Player} bought {Qty} {Item} at {Port}", player.Name, qty, itemId, port.Id);
        return CommandResult.Ok();
    }
}
