using CommunityToolkit.Mvvm.ComponentModel;

namespace ContactListApp.Models
{
    public partial class MyContact : ObservableObject
    {
        [ObservableProperty] public string? name;
        [ObservableProperty] public string? email;
        [ObservableProperty] public string? phoneNumber;
        [ObservableProperty] public string? description;
    }
}
