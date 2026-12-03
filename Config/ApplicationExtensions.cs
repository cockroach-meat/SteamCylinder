using SteamCylinder.Core;

namespace SteamCylinder.Services.Config;

public static class ApplicationExtensions
{
    public static IConfig GetConfig(this Application application)
    {
        return application.Services.Get<IConfig>();
    }
}
