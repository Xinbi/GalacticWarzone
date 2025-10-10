namespace GalacticWarzone.Client;

[AttributeUsage(AttributeTargets.Class)]
public sealed class CommandAttribute : Attribute
{
    public string Name { get; }
    public string[] Aliases { get; }
    public CommandAttribute(string name, params string[] aliases)
        => (Name, Aliases) = (name, aliases);
}