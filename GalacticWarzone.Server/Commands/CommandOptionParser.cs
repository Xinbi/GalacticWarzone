namespace GalacticWarzone.Server.Commands;

internal static class CommandOptionParser
{
    public static string? GetOption(IReadOnlyList<string> args, string name)
    {
        var prefix = $"--{name}=";
        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            if (arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return arg[prefix.Length..];
            }

            if (arg.Equals($"--{name}", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Count)
            {
                return args[i + 1];
            }
        }

        return null;
    }

    public static bool HasFlag(IReadOnlyList<string> args, string name)
        => args.Any(a => a.Equals($"--{name}", StringComparison.OrdinalIgnoreCase));
}
