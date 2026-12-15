using System.Reflection;

namespace SteamCylinder.Services.Config;

public sealed class ConfigData
{
    public AuthConfigData Auth { get; set; } = new();
    public UrlOverrideConfigData UrlOverride { get; set; } = new();
    public string LibraryLocation { get; set; } = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "games");
    public string LinuxExeLauncher { get; set; } = "wine";
}

public sealed class AuthConfigData
{
    public string? WebAPIToken { get; set; }
    public string? Username { get; set; }
    public string? Id { get; set; }
}

public sealed class UrlOverrideConfigData
{
    public string? GbeUrl { get; set; }
    public string? SteamCMDUrl { get; set; }
}
