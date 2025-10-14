using Microsoft.Extensions.Configuration;

namespace GalacticWarzone.Server.Infrastructure;

public sealed class ServerFileSystem
{
    private readonly IConfiguration _configuration;

    public ServerFileSystem(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GalaxyFile => ResolvePath(_configuration["server:galaxyFile"] ?? "galaxy.json");

    public string PlayersFile => ResolvePath(_configuration["server:playersFile"] ?? "players.json");

    private static string ResolvePath(string path)
    {
        if (Path.IsPathRooted(path))
        {
            return path;
        }

        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, path));
    }
}
