using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactListApp.Models;

namespace ContactListApp.ViewModels
{
    [QueryProperty(nameof(Contact), "SelectedContact")]
    public partial class ContactDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        MyContact? contact;

        [RelayCommand]
        async Task Back()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
