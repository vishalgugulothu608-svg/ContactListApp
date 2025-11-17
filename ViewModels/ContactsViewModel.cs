using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactListApp.Models;
using System.Collections.ObjectModel;

namespace ContactListApp.ViewModels
{
    public partial class ContactsViewModel : ObservableObject
    {
        public ObservableCollection<MyContact> Contacts => ContactStore.Contacts;

        [RelayCommand]
        async Task AddNew()
        {
            await Shell.Current.GoToAsync(nameof(ContactListApp.Views.MainPage));
        }

        [RelayCommand]
        async Task Select(MyContact contact)
        {
            if (contact == null) return;

            await Shell.Current.GoToAsync(
                nameof(ContactListApp.Views.ContactDetailsPage),
                new Dictionary<string, object> { { "SelectedContact", contact } }
            );
        }
    }
}
