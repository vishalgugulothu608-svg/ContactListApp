using System.Collections.ObjectModel;
using ContactListApp.Models;

namespace ContactListApp.ViewModels
{
    public static class ContactStore
    {
        public static ObservableCollection<MyContact> Contacts { get; } = new();
    }
}
