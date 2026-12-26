using SteamCylinder.Core;
using SteamCylinder.Services.Config;
using SteamCylinder.Services.GameManager;
using SteamCylinder.Services.GamePatcher;
using SteamCylinder.Shared;

namespace SteamCylinder.Services.UI.Windows;

internal class GameInfo : Window
{
    private IHttpClient _httpClient = null!;
    private IGameManager _gameManager = null!;
    private IGamePatcher _gamePatcher = null!;
    private IConfig _config = null!;

    private Gtk.Picture _gameWideCapsule = null!;
    private Gtk.Label _nameLabel = null!;
    private Gtk.Label _devLabel = null!;

    private Gtk.Button _playButton = null!;

    private SteamAppInfo _appInfo = null!;

    public GameInfo(ServiceLocator services, Gtk.Application application, SteamAppInfo appInfo) : base(services, application) { _appInfo = appInfo; }

    protected override void CreateControls(BaseWindow window)
    {
        //
        // _playButton
        //
        _playButton = Gtk.Button.New();
        _playButton.Label = _appInfo.IsInstalled ? "Играть" : "Установить";
        _playButton.SetMarginStart(25);
        _playButton.SetMarginEnd(25);
        _playButton.SetMarginTop(10);
        _playButton.SetMarginBottom(25);
        _playButton.SetSizeRequest(250, 25);
        _playButton.OnClicked += (_, _) => _ = PlayButtonClicked();

        //
        // _gameWideCapsule
        //
        _gameWideCapsule = Gtk.Picture.NewForFilename($"{Path.GetDirectoryName(Environment.ProcessPath)}{Path.DirectorySeparatorChar}assets{Path.DirectorySeparatorChar}wide-capsule-placeholder.jpg");
        _gameWideCapsule.SetHexpand(true);
        _gameWideCapsule.SetContentFit(Gtk.ContentFit.Cover);

        //
        // _nameLabel
        //
        _nameLabel = Gtk.Label.New("");
        _nameLabel.SetMarginStart(10);
        _nameLabel.SetMarginEnd(10);
        _nameLabel.SetMarginTop(10);
        _nameLabel.SetMarginBottom(10);
        _nameLabel.SetMarkup($"<span size='x-large'>{_appInfo.Name}</span>");

        //
        // _devLabel
        //
        _devLabel = Gtk.Label.New("");
        _devLabel.SetMarginStart(10);
        _devLabel.SetMarginEnd(10);
        _devLabel.SetMarginTop(10);
        _devLabel.SetMarginBottom(10);

        //
        // Content
        //
        Gtk.Box content = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        content.Append(_gameWideCapsule);
        content.Append(_nameLabel);
        content.Append(_devLabel);
        content.Append(_playButton);

        //
        // Window
        //
        window.Title = "Об игре";
        window.SetDefaultSize(400, 300);
        window.SetChild(content);
    }

    protected override async Task HandleWindowOpenAsync(BaseWindow window)
    {
        _gameManager = Services.Get<IGameManager>();
        _gamePatcher = Services.Get<IGamePatcher>();
        _httpClient = Services.Get<IHttpClient>();
        _config = Services.Get<IConfig>();

        if (!_appInfo.IsInstalled)
        {
            _appInfo.MergeWith(await _gameManager.GetGameInfoAsync(_appInfo.Id));
        }

        _devLabel.SetText($"By {_appInfo.Developer}");

        Console.WriteLine(_appInfo.CapsuleURL);
        _gameWideCapsule.SetFilename(_appInfo.CapsuleURL);
    }

    private async Task PlayButtonClicked()
    {
        if (_appInfo.IsInstalled) await LaunchGameAsync(_appInfo);
        else await InstallGameAsync(_appInfo);
    }

    private async Task LaunchGameAsync(SteamAppInfo game)
    {

        try
        {
            if (game.Directory.Length == 0 || game.ExecutableName.Length == 0)
            {
                SteamAppInfo details = await _gameManager.GetGameInfoAsync(game.Id);
                game.MergeWith(details);
            }

            string executablePath = game.ExecutablePath;

            if (!File.Exists(executablePath))
                throw new FileNotFoundException("Исполняемый файл не найден", executablePath);

            System.Diagnostics.ProcessStartInfo startInfo = _config.WrapExecutable(executablePath, string.Empty);
            System.Diagnostics.Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
        }
    }

    private async Task InstallGameAsync(SteamAppInfo game)
    {
        try
        {
            _playButton.Label = "Установка...";
            _playButton.Sensitive = false;

            SteamAppInfo install = await _gameManager.InstallSteamGameAsync(game.Id);

            //game.MergeWith(install);
            game.IsInstalled = true;

            await _gamePatcher.InjectGBEAsync(game.Id);

            _playButton.Label = "Играть";
            _playButton.Sensitive = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
        }
    }
}
