using System.Reflection;

namespace SteamCylinder.Services.Config;

public sealed class ConfigData
{
    public AuthConfigData Auth { get; set; } = new();
    public string LibraryLocation { get; set; } = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "games");
}

public sealed class AuthConfigData
{
    public string? WebAPIToken { get; set; }
    public string? Username { get; set; }
    public string? Id { get; set; }
}
