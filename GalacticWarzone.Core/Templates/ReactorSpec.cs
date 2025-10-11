namespace GalacticWarzone.Core.Templates;

public sealed class ReactorSpec
{
    public string Id { get; set; } = string.Empty;     // "reactor.mki"
    public string Name { get; set; } = string.Empty;
    public int Class { get; set; } = 1;      // must be <= hull.MaxReactorClass
    public int Output { get; set; } = 12;    // contributes PowerCap
}