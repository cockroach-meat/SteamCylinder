using SteamCylinder.Core;

namespace SteamCylinder.Services.Config;

public static class ApplicationBuilderExtensions
{
    public static ApplicationBuilder AddConfig(this ApplicationBuilder builder)
    {
        builder.Services.AddSingletonService<IConfig>(new Config());
        return builder;
    }
}
