using SteamCylinder.Core;
using SteamCylinder.Services.AuthManager;
using SteamCylinder.Services.SteamCMD;
using SteamCylinder.Services.UI.Windows;

namespace SteamCylinder.Services.UI;

public class UI : IUI
{
    ServiceLocator _serviceLocator = null!;

    public void Initialize(ServiceLocator serviceLocator)
    {
        _serviceLocator = serviceLocator;
    }

    public async void StartUI()
    {
        Gtk.Application application = Gtk.Application.New("io.github.cockroach-meat.SteamCylinder", Gio.ApplicationFlags.FlagsNone);

        application.OnActivate += (sender, args) =>
        {
            Console.WriteLine("Мыр");
            LoadingScreen loadingScreen = new(_serviceLocator, application);
            BaseWindow window = loadingScreen.CreateWindow();
            window.Present();
        };

        application.RunWithSynchronizationContext(null);

    }
}
