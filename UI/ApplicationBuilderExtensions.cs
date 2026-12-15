using SteamCylinder.Core;

namespace SteamCylinder.Services.UI;

public static class ApplicationBuilderExtensions
{
    public static ApplicationBuilder AddUI(this ApplicationBuilder builder)
    {
        builder.Services.AddSingletonService<IUI>(new UI());
        return builder;
    }
}
