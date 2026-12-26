using SteamCylinder.Core;

namespace SteamCylinder.Services.SteamWebAPI;

public static class ApplicationBuilderExtensions
{
    public static ApplicationBuilder AddSteamWebAPI(this ApplicationBuilder builder)
    {
        builder.Services.AddSingletonService<ISteamWebAPI>(new SteamWebAPI());
        return builder;
    }
}
