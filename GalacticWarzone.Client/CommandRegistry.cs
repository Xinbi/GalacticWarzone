using System.Reflection;
using GalacticWarzone.Client.Commands;

namespace GalacticWarzone.Client;

public static class CommandRegistry
{
    public static List<IClientCommand> LoadAll()
    {
        var list = new List<IClientCommand>();
        var asm = Assembly.GetExecutingAssembly();

        foreach (var t in asm.GetTypes())
        {
            if (t.IsAbstract) continue;
            if (!typeof(IClientCommand).IsAssignableFrom(t)) continue;

            // If the command has CommandAttribute, we can set Name/Aliases from it if needed
            if (Activator.CreateInstance(t) is IClientCommand cmd)
                list.Add(cmd);
        }

        // Fallback order preference (Quit/Help first, then others)
        return list.OrderBy(c => c.Name).ToList();
    }

    public static IClientCommand? Resolve(List<IClientCommand> commands, string input)
        => commands.FirstOrDefault(c => c.CanHandle(input));
}