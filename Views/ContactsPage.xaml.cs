using ContactListApp.Models;
using ContactListApp.ViewModels;

namespace ContactListApp.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is MyContact contact &&
            BindingContext is ContactsViewModel vm)
        {
            vm.SelectCommand.Execute(contact);
        }
    }
}
