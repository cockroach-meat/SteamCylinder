using SteamCylinder.Core;

namespace SteamCylinder.Services.SteamWebAPI;

public static class ApplicationExtensions
{
    public static ISteamWebAPI GetSteamWebAPI(this Application application)
    {
        return application.Services.Get<ISteamWebAPI>();
    }
}
