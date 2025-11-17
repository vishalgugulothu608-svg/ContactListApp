using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactListApp.Models;

namespace ContactListApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty] string? name;
        [ObservableProperty] string? email;
        [ObservableProperty] string? phoneNumber;
        [ObservableProperty] string? description;

        [RelayCommand]
        async Task Save()
        {
            ContactStore.Contacts.Add(new MyContact
            {
                Name = Name,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Description = Description
            });

            await Shell.Current.GoToAsync(nameof(ContactListApp.Views.ContactsPage));
        }
    }
}
