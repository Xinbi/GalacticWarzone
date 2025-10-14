using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GalacticWarzone.Server.Commands;

public sealed class CommandContext
{
    public required string[] Args { get; init; }
    public required IServiceProvider Services { get; init; }
    public required ILogger Logger { get; init; }
}
