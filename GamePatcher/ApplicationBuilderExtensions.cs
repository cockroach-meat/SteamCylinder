using SteamCylinder.Core;

namespace SteamCylinder.Services.GamePatcher;

public static class ApplicationBuilderExtensions
{
    public static ApplicationBuilder AddGamePatcher(this ApplicationBuilder builder)
    {
        builder.Services.AddSingletonService<IGamePatcher>(new GamePatcher());
        return builder;
    }
}
