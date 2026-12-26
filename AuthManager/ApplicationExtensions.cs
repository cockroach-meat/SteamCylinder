using SteamCylinder.Core;

namespace SteamCylinder.Services.AuthManager;

public static class ApplicationExtensions
{
    public static IAuthManager GetAuthManager(this Application application)
    {
        return application.Services.Get<IAuthManager>();
    }
}
