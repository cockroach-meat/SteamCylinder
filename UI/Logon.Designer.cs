namespace UI
{
    [GObject.Subclass<Gtk.Window>]
    public partial class Logon
    {
        public static new Logon New()
        {
            return NewWithProperties([]);
        }

        // Initializer for the BoxLayout class.
        // This method sets up the window and its contents.
        // Gtk.Application is passed in so we can access the application in this app
        // we will use the reference to the Gtk.Application to quit from a button.
        partial void Initialize()
        {
            Title = "Sign in to Steam";
            SetDefaultSize(300, 30);

            LoginButton = Gtk.Button.New();
            LoginButton.Label = "Sign in"; // Same as helloButton.SetLabel("Say Hello")
            LoginButton.SetMarginStart(25);  // Left margin
            LoginButton.SetMarginEnd(25);    // Right margin
            LoginButton.SetMarginTop(25);    // Top margin
            LoginButton.SetMarginBottom(25); // Bottom margin
            LoginButton.SetSizeRequest(250, 25);

            // Create a Gtk.Label with a blank label
            LoginLabel = Gtk.Label.New("Sigh in to Steam");
            LoginLabel.SetMarginStart(10);  // Left margin
            LoginLabel.SetMarginEnd(10);    // Right margin
            LoginLabel.SetMarginTop(10);    // Top margin
            LoginLabel.SetMarginBottom(10); // Bottom margin
            LoginLabel.SetMarkup("<span size='x-large'>Sigh in to Steam</span>");

            // Create a Gtk.Entry and then set placeholder text telling the user
            // what they need to do.
            LoginEntry = Gtk.Entry.New();
            LoginEntry.PlaceholderText = "Sigh in with account name";
            LoginEntry.SetMarginStart(10);  // Left margin
            LoginEntry.SetMarginEnd(10);    // Right margin
            LoginEntry.SetMarginTop(10);    // Top margin
            LoginEntry.SetMarginBottom(5); // Bottom margin
            LoginEntry.SetSizeRequest(280, 25);

            PasswordEntry = Gtk.PasswordEntry.New();
            PasswordEntry.PlaceholderText = "Password";
            PasswordEntry.SetMarginStart(10);  // Left margin
            PasswordEntry.SetMarginEnd(10);    // Right margn
            PasswordEntry.SetMarginTop(5);    // Top margin
            PasswordEntry.SetMarginBottom(10); // Bottom margin
            PasswordEntry.SetSizeRequest(280, 25);

            // Creates a Gtk.Box widget with a vertical orientation.
            // This will allow you to add multiple widgets stacked vertically
            // with each new appended widget stacking below the widget above it.
            VerticalBox = Gtk.Box.New(Gtk.Orientation.Vertical, 0);

            // Creates a Gtk.Box widget with a horizontal orientation.
            // This will allow you to add multiple widgets stacked horizontally
            // with each new appended widget stacking to the right of the widget
            // beside it.
            HorizontalBox = Gtk.Box.New(Gtk.Orientation.Horizontal, 0);

            // Creates a Gtk.Box widget with a vertical orientation.
            // Then the SetVexpand is set to true so the widget takes up all the
            // available vertical space between the widgets above it and below it.
            // This is useful to make the widgets below the spacer be at the bottom
            // of the window even when it is resized to be larger or smaller.
            VerticalSpacer = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
            VerticalSpacer.SetVexpand(true);

            // This will add the widgets to the vBox Gtk.Box widget with each new
            // append adding the new widget below the one above it.
            VerticalBox.Append(LoginLabel);
            VerticalBox.Append(LoginEntry);
            VerticalBox.Append(PasswordEntry);
            // The vSpacer is used to create a gap between the widgets above and
            // below the vSpacer. It will force the widgets in the hBox to be at
            // the bottom of the window.
            VerticalBox.Append(VerticalSpacer);
            VerticalBox.Append(LoginButton);

            // This sets the child of the window to be the vBox Gtk.Box widget.
            // This will show all the widgets in the vBox in the window.
            Child = VerticalBox;
            LoginButton.OnClicked += (_, _) => LoginButtonClicked();
        }

        Gtk.Button LoginButton;
        Gtk.Box LoginButtonBox;
        // Gtk.Image LoginButtonIcon;
        // Gtk.Label LoginButtonLabel;

        Gtk.Entry LoginEntry;
        Gtk.PasswordEntry PasswordEntry;

        Gtk.Label LoginLabel;

        Gtk.Box VerticalBox;
        Gtk.Box HorizontalBox;

        Gtk.Box VerticalSpacer;
    }
}

