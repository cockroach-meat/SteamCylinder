using SteamCylinder.Core;

namespace SteamCylinder.Services.GamePatcher;

public static class ApplicationExtensions
{
    public static IGamePatcher GetGamePatcher(this Application application)
    {
        return application.Services.Get<IGamePatcher>();
    }
}
