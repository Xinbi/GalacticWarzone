namespace GalacticWarzone.Client
{
    public sealed class CommandContext
    {
        public HttpClient Http { get; }
        public string BaseUrl { get; }
        public string PlayerName { get; }
        public CommandContext(HttpClient http, string baseUrl, string playerName)
            => (Http, BaseUrl, PlayerName) = (http, baseUrl.TrimEnd('/'), playerName);
    }
}
