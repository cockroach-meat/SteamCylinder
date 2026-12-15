using SteamCylinder.Core;
using SteamCylinder.Services.SteamCMD;
using SteamCylinder.Services.AuthManager;

namespace SteamCylinder.Services.UI.Windows;

internal class Logon : Window
{
    private ISteamCMD _steamCMD;
    private IAuthManager _authManager;

    private Gtk.Button _loginButton;
    private Gtk.Box _loginButtonBox;

    private Gtk.Entry _loginEntry;
    private Gtk.PasswordEntry _passwordEntry;

    private Gtk.Label _loginLabel;
    private Gtk.Label _errorLabel;

    private Gtk.Box _verticalBox;
    private Gtk.Box _horizontalBox;

    private Gtk.Box _verticalSpacer;

    public Logon(ServiceLocator services, Gtk.Application application) : base(services, application){}

    protected override void CreateControls(BaseWindow window)
    {
        //
        // LoginButton
        //
        _loginButton = Gtk.Button.New();
        _loginButton.Label = "Sign in";
        _loginButton.SetMarginStart(25);
        _loginButton.SetMarginEnd(25);
        _loginButton.SetMarginTop(20);
        _loginButton.SetMarginBottom(25);
        _loginButton.SetSizeRequest(250, 25);
        _loginButton.OnClicked += (_, _) => LoginButtonClicked();

        //
        // LoginLabel
        //
        _loginLabel = Gtk.Label.New("Sigh in to Steam");
        _loginLabel.SetMarginStart(10);
        _loginLabel.SetMarginEnd(10);
        _loginLabel.SetMarginTop(10);
        _loginLabel.SetMarginBottom(10);
        _loginLabel.SetMarkup("<span size='x-large'>Sigh in to Steam</span>");

        //
        // LoginEntry
        //
        _loginEntry = Gtk.Entry.New();
        _loginEntry.PlaceholderText = "Sigh in with account name";
        _loginEntry.SetMarginStart(10);
        _loginEntry.SetMarginEnd(10);
        _loginEntry.SetMarginTop(10);
        _loginEntry.SetMarginBottom(5);
        _loginEntry.SetSizeRequest(280, 25);

        //
        // PasswordEntry
        //
        _passwordEntry = Gtk.PasswordEntry.New();
        _passwordEntry.PlaceholderText = "Password";
        _passwordEntry.SetMarginStart(10);
        _passwordEntry.SetMarginEnd(10);
        _passwordEntry.SetMarginTop(5);
        _passwordEntry.SetMarginBottom(10);
        _passwordEntry.SetSizeRequest(280, 25);

        //
        // _errorLabel
        //
        _errorLabel = Gtk.Label.New(string.Empty);
        _errorLabel.SetMarkup("<span foreground='red'></span>");

        //
        // HorizontalBox
        //
        _horizontalBox = Gtk.Box.New(Gtk.Orientation.Horizontal, 0);

        //
        // VerticalSpacer
        //
        _verticalSpacer = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        _verticalSpacer.SetVexpand(true);

        //
        // VerticalBox
        //
        _verticalBox = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        _verticalBox.Append(_loginLabel);
        _verticalBox.Append(_loginEntry);
        _verticalBox.Append(_passwordEntry);
        _verticalBox.Append(_errorLabel);
        _verticalBox.Append(_verticalSpacer);
        _verticalBox.Append(_loginButton);

        //
        // Window
        //
        window.Title = "Sign in to Steam";
        window.SetDefaultSize(300, 30);
        window.Child = _verticalBox;
    }

    public void LoginButtonClicked()
    {
        _authManager
            .SetUsername(_loginEntry.GetText())
            .SetPassword(_passwordEntry.GetText());

        _loginButton.Sensitive = false;

        Task.Run(async () => {
            AuthResult result = await _authManager.AuthenticateAsync();

            if (result == AuthResult.InvalidPassword)
            {
                _errorLabel.SetMarkup("<span foreground='red'>Неверный пароль</span>");
                _passwordEntry.SetText(string.Empty);
                _loginButton.Sensitive = true;
            }
            if (result == AuthResult.SteamGuardCodeNeeded)
            {
                _errorLabel.SetMarkup("<span foreground='red'>Требуется 2FA</span>");
                _passwordEntry.SetText(string.Empty);
                _loginButton.Sensitive = true;
            }
            if (result == AuthResult.Success)
            {
                _authManager.SaveCredentials();
                _errorLabel.SetMarkup("<span foreground='lime'>Успех!</span>");
                _passwordEntry.SetText(string.Empty);
                _loginButton.Sensitive = true;
                Console.WriteLine("Library should open");
            }
        });
    }



    protected override async Task HandleWindowOpenAsync(BaseWindow window)
    {
        _steamCMD = Services.Get<ISteamCMD>();
        _authManager = Services.Get<IAuthManager>();

        //window.Close();
    }

}
