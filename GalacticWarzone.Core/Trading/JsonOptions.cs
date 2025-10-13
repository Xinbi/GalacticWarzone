using System.Text.Json;

namespace GalacticWarzone.Core.Trading;

internal static class JsonOptions
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };
}
