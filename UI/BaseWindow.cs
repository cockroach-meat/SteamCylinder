using SteamCylinder.Core;

namespace SteamCylinder.Services.UI;

[GObject.Subclass<Gtk.Window>]
internal partial class BaseWindow
{
    public ServiceLocator Services { get; set; } = null!;
    public Action<BaseWindow> CreateControls { get; set; } = null!;
    public Func<BaseWindow, Task> HandleWindowOpen { get; set; } = null!;

    public static BaseWindow New(Gtk.Application application, Action<BaseWindow> createControls, Func<BaseWindow, Task> handleWindowOpen)
    {
        BaseWindow window = NewWithProperties([]);
        window.Application = application;
        window.CreateControls = createControls;
        window.HandleWindowOpen = handleWindowOpen;
        return window;
    }

    partial void Initialize()
    {
        OnShow += (_, _) =>
        {
            try
            {
                CreateControls(this);
                _ = HandleWindowOpen(this);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.GetType().FullName}: {ex.Message} | {ex.StackTrace}");
                Environment.Exit(1);
            }
        };
    }

}

internal class Window
{
    protected ServiceLocator Services { get; set; }
    protected Gtk.Application Application { get; set; }

    public Window(ServiceLocator services, Gtk.Application application)
    {
        Services = services;
        Application = application;
    }

    public BaseWindow CreateWindow()
    {
        return BaseWindow.New(Application, CreateControls, HandleWindowOpenAsync);
    }

    protected virtual void Open<T>(params object[] args) where T : Window
    {
        List<object> arguments = new();
        arguments.Add(Services);
        arguments.Add(Application);
        arguments.AddRange(args);
        T? window = Activator.CreateInstance(typeof(T), arguments.ToArray()) as T;
        if (window is null)
            throw new InvalidOperationException($"Failed to instantiate {typeof(T).FullName}");

        BaseWindow baseWindow = window.CreateWindow();
        baseWindow.Present();
    }

    protected virtual void CreateControls(BaseWindow window){}
    protected virtual async Task HandleWindowOpenAsync(BaseWindow window){}
}
