using SteamCylinder.Core;
using SteamCylinder.Services.GameManager;
using SteamCylinder.Shared;

namespace SteamCylinder.Services.UI.Windows;

internal class Library : Window
{
    private IGameManager _gameManager = null!;
    private IHttpClient _httpClient = null!;

    private readonly List<SteamAppInfo> _games = [];
    // private readonly Dictionary<int, Gdk.Texture> _icons = new(); // это дело я реализовать не успею

    private Gio.ListStore _store = null!;
    private Gtk.SingleSelection _selection = null!;
    private Gtk.ListView _gamesList = null!;

    private bool _busy = false;

    public Library(ServiceLocator services, Gtk.Application application) : base(services, application) { }

    protected override void CreateControls(BaseWindow window)
    {
        //
        // GamesList
        //
        _store = Gio.ListStore.New(LibraryGameItem.GetGType());

        _selection = Gtk.SingleSelection.New(_store);
        _selection.Autoselect = false;
        _selection.CanUnselect = true;

        Gtk.SignalListItemFactory gameListFactory = Gtk.SignalListItemFactory.New();

        gameListFactory.OnSetup += (_, args) => GameListFactory_OnSetup(args);
        gameListFactory.OnBind += (_, args) => GameListFactory_OnBind(args);
        gameListFactory.OnUnbind += (_, args) => GameListFactory_OnUnbind(args);

        _gamesList = Gtk.ListView.New(_selection, gameListFactory);
        _gamesList.SetShowSeparators(true);
        _gamesList.SetSingleClickActivate(false);
        _gamesList.OnActivate += (sender, args) =>
        {
            if (_selection.GetObject(args.Position) is LibraryGameItem item)
                _ = LaunchGameAsync(item.Info);
        };

        Gtk.ScrolledWindow listScrolled = Gtk.ScrolledWindow.New();
        listScrolled.SetPolicy(Gtk.PolicyType.Never, Gtk.PolicyType.Automatic);
        listScrolled.SetVexpand(true);
        listScrolled.SetChild(_gamesList);


        //
        // Content
        //
        Gtk.Box content = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        content.Append(listScrolled);

        //
        // Window
        //
        window.Title = "Библиотека";
        window.SetDefaultSize(400, 600);
        window.SetChild(content);
    }

    protected override async Task HandleWindowOpenAsync(BaseWindow window)
    {
        _gameManager = Services.Get<IGameManager>();
        _httpClient = Services.Get<IHttpClient>();

        await LoadGamesAsync();
    }

    private void GameListFactory_OnSetup(Gtk.SignalListItemFactory.SetupSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem) return;

        // Gtk.Image icon = Gtk.Image.New();
        // icon.SetPixelSize(16);
        // icon.SetValign(Gtk.Align.Center);

        Gtk.Label name = Gtk.Label.New(string.Empty);
        name.SetHalign(Gtk.Align.Start);
        name.SetHexpand(true);
        name.SetEllipsize(Pango.EllipsizeMode.End);

        Gtk.Box box = Gtk.Box.New(Gtk.Orientation.Horizontal, 8);
        // box.Append(icon);
        box.Append(name);

        listItem.SetChild(box);
    }

    private void GameListFactory_OnBind(Gtk.SignalListItemFactory.BindSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem) return;
        if (listItem.Item is not LibraryGameItem item) return;
        if (listItem.Child is not Gtk.Box box) return;
        // if (box.GetFirstChild() is not Gtk.Image icon) return;
        if (box.GetFirstChild() is not Gtk.Label nameLabel) return;

        nameLabel.SetText(item.Info.Name);
        if (!item.Info.IsInstalled) nameLabel.AddCssClass("dim-label");
        else nameLabel.RemoveCssClass("dim-label");

    }

    private void GameListFactory_OnUnbind(Gtk.SignalListItemFactory.UnbindSignalArgs args)
    {
        if (args.Object is not Gtk.ListItem listItem) return;
        if (listItem.Child is not Gtk.Box box) return;
        if (box.GetFirstChild() is not Gtk.Image icon) return;

    }

    private async Task LoadGamesAsync()
    {
        if (_busy) return;
        _busy = true;

        try
        {
            IEnumerable<SteamAppInfo> games = await _gameManager.GetAvailableGamesAsync();

            _games.Clear();
            _games.AddRange(games.OrderBy(g => g.Name, StringComparer.CurrentCultureIgnoreCase));

            RebuildList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
        }
        finally
        {
            _busy = false;
        }
    }

    private void RebuildList()
    {
        _store.RemoveAll();

        foreach (SteamAppInfo game in _games)
        {
            _store.Append(LibraryGameItem.New(game));
        }
    }

    private async Task LaunchGameAsync(SteamAppInfo game)
    {
        if (_busy) return;

        if (!game.IsInstalled)
        {
            // Установку не завезли
            return;
        }

        _busy = true;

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



            System.Diagnostics.ProcessStartInfo startInfo = new()
            {
                WorkingDirectory = game.Directory,
                UseShellExecute = false
            };

            if (OperatingSystem.IsLinux() && executablePath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                startInfo.FileName = "wine";
                startInfo.ArgumentList.Add(executablePath);
            }
            else
            {
                startInfo.FileName = executablePath;
            }

            System.Diagnostics.Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
        }
        finally
        {
            _busy = false;
        }
    }

}

[GObject.Subclass<GObject.Object>]
internal partial class LibraryGameItem
{
    public SteamAppInfo Info { get; set; } = new();

    public static LibraryGameItem New(SteamAppInfo info)
    {
        LibraryGameItem item = NewWithProperties([]);
        item.Info = info;
        return item;
    }
}
