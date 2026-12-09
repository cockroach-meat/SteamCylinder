namespace UI
{
    [GObject.Subclass<Gtk.Window>]
    public partial class Logon
    {
        public static new Logon New()
        {
            return NewWithProperties([]);
        }

        partial void Initialize()
        {
            //
            // LoginButton
            //
            LoginButton = Gtk.Button.New();
            LoginButton.Label = "Sign in";
            LoginButton.SetMarginStart(25);
            LoginButton.SetMarginEnd(25);
            LoginButton.SetMarginTop(25);
            LoginButton.SetMarginBottom(25);
            LoginButton.SetSizeRequest(250, 25);
            LoginButton.OnClicked += (_, _) => LoginButtonClicked();

            //
            // LoginLabel
            //
            LoginLabel = Gtk.Label.New("Sigh in to Steam");
            LoginLabel.SetMarginStart(10);
            LoginLabel.SetMarginEnd(10);
            LoginLabel.SetMarginTop(10);
            LoginLabel.SetMarginBottom(10);
            LoginLabel.SetMarkup("<span size='x-large'>Sigh in to Steam</span>");

            //
            // LoginEntry
            //
            LoginEntry = Gtk.Entry.New();
            LoginEntry.PlaceholderText = "Sigh in with account name";
            LoginEntry.SetMarginStart(10);
            LoginEntry.SetMarginEnd(10);
            LoginEntry.SetMarginTop(10);
            LoginEntry.SetMarginBottom(5);
            LoginEntry.SetSizeRequest(280, 25);

            //
            // PasswordEntry
            //
            PasswordEntry = Gtk.PasswordEntry.New();
            PasswordEntry.PlaceholderText = "Password";
            PasswordEntry.SetMarginStart(10);
            PasswordEntry.SetMarginEnd(10);
            PasswordEntry.SetMarginTop(5);
            PasswordEntry.SetMarginBottom(10);
            PasswordEntry.SetSizeRequest(280, 25);

            //
            // HorizontalBox
            //
            HorizontalBox = Gtk.Box.New(Gtk.Orientation.Horizontal, 0);

            //
            // VerticalSpacer
            //
            VerticalSpacer = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
            VerticalSpacer.SetVexpand(true);

            //
            // VerticalBox
            //
            VerticalBox = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
            VerticalBox.Append(LoginLabel);
            VerticalBox.Append(LoginEntry);
            VerticalBox.Append(PasswordEntry);
            VerticalBox.Append(VerticalSpacer);
            VerticalBox.Append(LoginButton);

            //
            // Window
            //
            Title = "Sign in to Steam";
            SetDefaultSize(300, 30);
            Child = VerticalBox;
        }

        private Gtk.Button LoginButton;
        private Gtk.Box LoginButtonBox;

        private Gtk.Entry LoginEntry;
        private Gtk.PasswordEntry PasswordEntry;

        private Gtk.Label LoginLabel;

        private Gtk.Box VerticalBox;
        private Gtk.Box HorizontalBox;

        private Gtk.Box VerticalSpacer;
    }
}

