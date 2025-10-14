using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GalacticWarzone.Server.Commands;

public sealed class CommandRouter
{
    private readonly IReadOnlyDictionary<string, Type> _map;
    private readonly IServiceProvider _sp;
    private readonly ILogger<CommandRouter> _log;

    public CommandRouter(IEnumerable<ICommand> commands, IServiceProvider sp, ILogger<CommandRouter> log)
    {
        _sp = sp;
        _log = log;
        _map = commands.ToDictionary(c => c.Name, c => c.GetType(), StringComparer.OrdinalIgnoreCase);
    }

    public async Task<int> RouteAsync(string[] args, CancellationToken ct)
    {
        if (args.Length == 0 || args[0] is "-h" or "--help")
        {
            PrintHelp();
            return 0;
        }

        var verb = args[0];
        if (!_map.TryGetValue(verb, out var type))
        {
            _log.LogError("Unknown command: {Verb}", verb);
            PrintHelp();
            return 2;
        }

        var cmd = (ICommand)_sp.GetRequiredService(type);
        var ctx = new CommandContext
        {
            Args = args.Skip(1).ToArray(),
            Services = _sp,
            Logger = _sp.GetRequiredService<ILoggerFactory>().CreateLogger(type)
        };
        var res = await cmd.ExecuteAsync(ctx, ct);
        if (!res.Success && !string.IsNullOrWhiteSpace(res.Message))
        {
            _log.LogError("{Msg}", res.Message);
        }
        else if (!string.IsNullOrWhiteSpace(res.Message))
        {
            _log.LogInformation("{Msg}", res.Message);
        }
        return res.ExitCode;
    }

    private void PrintHelp()
    {
        _log.LogInformation("Server commands:");
        foreach (var (name, type) in _map.OrderBy(m => m.Key))
        {
            var cmd = (ICommand)_sp.GetRequiredService(type);
            _log.LogInformation("  {Name,-20} {Desc}", name, cmd.Description);
        }
    }
}
