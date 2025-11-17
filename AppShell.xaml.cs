namespace ContactListApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(Views.MainPage), typeof(Views.MainPage));
        Routing.RegisterRoute(nameof(Views.ContactsPage), typeof(Views.ContactsPage));
        Routing.RegisterRoute(nameof(Views.ContactDetailsPage), typeof(Views.ContactDetailsPage));
    }
}
