using SteamCylinder.Core;
using SteamCylinder.Services.SteamCMD;
using SteamCylinder.Services.AuthManager;
using SteamCylinder.Services.GamePatcher;

namespace SteamCylinder.Services.UI.Windows;

internal class LoadingScreen : Window
{
    private Gtk.Label _loadingLabel = null!;
    // private Gtk.ProgressBar _progressBar = null!;
    // private Gtk.Button _cancelButton = null!;
    private Gtk.Box _verticalBox = null!;

    public LoadingScreen(ServiceLocator services, Gtk.Application application) : base(services, application){}

    protected override void CreateControls(BaseWindow window)
    {
        //
        // _loadingLabel
        //
        _loadingLabel = Gtk.Label.New(string.Empty);
        _loadingLabel.SetMarginStart(10);
        _loadingLabel.SetMarginEnd(10);
        _loadingLabel.SetMarginTop(10);
        _loadingLabel.SetMarginBottom(10);

        //
        // ProgressBar
        //
        // _progressBar = Gtk.ProgressBar.New();
        // _progressBar.SetMarginStart(10);
        // _progressBar.SetMarginEnd(10);
        // _progressBar.SetMarginTop(10);
        // _progressBar.SetMarginBottom(10);

        //
        // CancelButton
        //
        // _cancelButton = Gtk.Button.New();
        // _cancelButton.Label = "Cancel";
        // _cancelButton.SetMarginStart(10);
        // _cancelButton.SetMarginEnd(10);
        // _cancelButton.SetMarginTop(10);
        // _cancelButton.SetMarginBottom(10);
        // CancelButton.OnClicked += (_, _) => CancelButtonClicked();

        //
        // VerticalBox
        //
        _verticalBox = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        _verticalBox.Append(_loadingLabel);

        //
        // Window
        //
        window.Title = "Loading...";
        window.SetDefaultSize(300, 30);
        window.Child = _verticalBox;
        window.Resizable = false;
        window.Titlebar?.Visible = false;
    }

    protected override async Task HandleWindowOpenAsync(BaseWindow window)
    {
        ISteamCMD steamCMD = Services.Get<ISteamCMD>();
        IAuthManager authManager = Services.Get<IAuthManager >();
        IGamePatcher gamePatcher = Services.Get<IGamePatcher>();

        _loadingLabel.SetText("Проверка GBE...");

        await gamePatcher.EnsureDownloadGBEAsync();

        _loadingLabel.SetText("Пожалуйста, подождите...");

        if (steamCMD.IsInstalled)
        {
            await steamCMD.EnsureDownloadAsync();

            if (authManager.HasCachedCredentials())
            {
                Console.WriteLine("HasCachedCredentials");
                bool authResult = await authManager.LoginWithCachedCredentials();

                if (authResult)
                {
                    Console.WriteLine("Library should open");
                    Open<Library>();
                    // Library library = Library.New();
                    // library.Application = Application;
                    // library.Present();
                }
                else
                {
                    Console.WriteLine("Logon should open");
                    Open<Logon>();
                }
            }
            else
            {
                Console.WriteLine("HasntCachedCredentials");
                Console.WriteLine("Logon should open");
                Open<Logon>();
                // Logon logon = Logon.New();
                // logon.Application = Application;
                // logon.Present();
            }
        }
        else
        {
            _loadingLabel.SetText("Скачивание SteamCMD...");
            await steamCMD.EnsureDownloadAsync();

            await HandleWindowOpenAsync(window);
            return;
        }

        window.Close();
    }
}
