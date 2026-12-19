using SteamCylinder.Core;
using SteamCylinder.Services.SteamCMD;
using SteamCylinder.Services.AuthManager;

namespace SteamCylinder.Services.UI.Windows;

internal class Logon : Window
{
    private ISteamCMD _steamCMD = null!;
    private IAuthManager _authManager = null!;

    private Gtk.Button _loginButton = null!;

    private Gtk.Entry _loginEntry = null!;
    private Gtk.PasswordEntry _passwordEntry = null!;
    private Gtk.PasswordEntry _tokenEntry = null!;

    private Gtk.Label _loginLabel = null!;
    private Gtk.Label _tokenLabel = null!;
    private Gtk.Label _errorLabel = null!;

    private Gtk.Box _verticalBox = null!;
    private Gtk.Box _horizontalBox = null!;

    private Gtk.Box _verticalSpacer = null!;

    private BaseWindow _window = null!;

    public Logon(ServiceLocator services, Gtk.Application application) : base(services, application){}

    protected override void CreateControls(BaseWindow window)
    {
        //
        // _loginButton
        //
        _loginButton = Gtk.Button.New();
        _loginButton.Label = "Sign in";
        _loginButton.SetMarginStart(25);
        _loginButton.SetMarginEnd(25);
        _loginButton.SetMarginTop(10);
        _loginButton.SetMarginBottom(25);
        _loginButton.SetSizeRequest(250, 25);
        _loginButton.OnClicked += (_, _) => LoginButtonClicked();

        //
        // _loginLabel
        //
        _loginLabel = Gtk.Label.New("Sigh in to Steam");
        _loginLabel.SetMarginStart(10);
        _loginLabel.SetMarginEnd(10);
        _loginLabel.SetMarginTop(10);
        _loginLabel.SetMarginBottom(10);
        _loginLabel.SetMarkup("<span size='x-large'>Sign in to Steam</span>");

        //
        // _loginEntry
        //
        _loginEntry = Gtk.Entry.New();
        _loginEntry.PlaceholderText = "Sign in with account name";
        _loginEntry.SetMarginStart(10);
        _loginEntry.SetMarginEnd(10);
        _loginEntry.SetMarginTop(10);
        _loginEntry.SetMarginBottom(5);
        _loginEntry.SetSizeRequest(280, 25);

        //
        // _passwordEntry
        //
        _passwordEntry = Gtk.PasswordEntry.New();
        _passwordEntry.PlaceholderText = "Password";
        _passwordEntry.SetMarginStart(10);
        _passwordEntry.SetMarginEnd(10);
        _passwordEntry.SetMarginTop(5);
        _passwordEntry.SetMarginBottom(5);
        _passwordEntry.SetSizeRequest(280, 25);

        //
        // _tokenEntry
        //
        _tokenEntry = Gtk.PasswordEntry.New();
        _tokenEntry.PlaceholderText = "Web API Token";
        _tokenEntry.SetMarginStart(10);
        _tokenEntry.SetMarginEnd(10);
        _tokenEntry.SetMarginTop(5);
        _tokenEntry.SetMarginBottom(10);
        _tokenEntry.SetSizeRequest(280, 25);

        //
        // _tokenLabel
        //
        _tokenLabel = Gtk.Label.New(string.Empty);
        _tokenLabel.SetMarkup("Don't know where to get one? <a href='https://steamcommunity.com/dev/apikey'>Click here!</a>");

        //
        // _errorLabel
        //
        _errorLabel = Gtk.Label.New(string.Empty);
        _errorLabel.SetMarkup("<span foreground='red'></span>");

        //
        // _horizontalBox
        //
        _horizontalBox = Gtk.Box.New(Gtk.Orientation.Horizontal, 0);

        //
        // _verticalSpacer
        //
        _verticalSpacer = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        _verticalSpacer.SetVexpand(true);

        //
        // _verticalBox
        //
        _verticalBox = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        _verticalBox.Append(_loginLabel);
        _verticalBox.Append(_loginEntry);
        _verticalBox.Append(_passwordEntry);
        _verticalBox.Append(_tokenEntry);
        _verticalBox.Append(_tokenLabel);
        _verticalBox.Append(_errorLabel);
        _verticalBox.Append(_verticalSpacer);
        _verticalBox.Append(_loginButton);

        //
        // window
        //
        window.Title = "Sign in to Steam";
        window.SetDefaultSize(300, 30);
        window.Child = _verticalBox;
    }

    public void LoginButtonClicked()
    {
        _authManager
            .SetUsername(_loginEntry.GetText())
            .SetPassword(_passwordEntry.GetText())
            .SetSteamWebAPIToken(_tokenEntry.GetText());

        _loginButton.Sensitive = false;

        Task.Run(async () => {
            AuthResult result = await _authManager.AuthenticateAsync();

            if (result == AuthResult.InvalidPassword)
            {
                _errorLabel.SetMarkup("<span foreground='red'>Wrong Password</span>");
                _passwordEntry.SetText(string.Empty);
                _loginButton.Sensitive = true;
            }
            if (result == AuthResult.SteamGuardCodeNeeded)
            {
                _errorLabel.SetMarkup("<span foreground='red'>2FA Required</span>");
                _passwordEntry.SetText(string.Empty);
                _loginButton.Sensitive = true;
                throw new NotImplementedException("я забыыр это доделать :skull:");
            }
            if (result == AuthResult.Success)
            {
                _authManager.SaveCredentials();
                _errorLabel.SetMarkup("<span foreground='lime'>Success! Library should open in a second</span>");
                _passwordEntry.SetText(string.Empty);
                Console.WriteLine("LoadingScreen should open");
                Open<LoadingScreen>();
                _window.Close();

            }
        });
    }



    protected override async Task HandleWindowOpenAsync(BaseWindow window)
    {
        _steamCMD = Services.Get<ISteamCMD>();
        _authManager = Services.Get<IAuthManager>();
        _window = window;

        //window.Close();
    }

}
