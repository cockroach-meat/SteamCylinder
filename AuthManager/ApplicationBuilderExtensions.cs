using SteamCylinder.Core;

namespace SteamCylinder.Services.AuthManager;

public static class ApplicationBuilderExtensions
{
    public static ApplicationBuilder AddAuthManager(this ApplicationBuilder builder)
    {
        builder.Services.AddSingletonService<IAuthManager>(new AuthManager());
        return builder;
    }
}
