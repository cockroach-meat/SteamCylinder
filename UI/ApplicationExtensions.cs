using SteamCylinder.Core;

namespace SteamCylinder.Services.UI;

public static class ApplicationExtensions
{
    public static IUI GetUI(this Application application)
    {
        return application.Services.Get<IUI>();
    }
}
