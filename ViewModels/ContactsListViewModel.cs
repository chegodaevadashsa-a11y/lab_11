using System.Collections.ObjectModel;
using System.Windows.Input;
using lab_11.Models;
using lab_11.Services;

namespace lab_11.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly INavigationService _navigation;

        public ObservableCollection<Contact> Contacts { get; private set; }

        private Contact _selectedContact;
        public Contact SelectedContact
        {
            get { return _selectedContact; }
            set { Set(ref _selectedContact, value, "SelectedContact"); }
        }

        public ICommand EditCommand { get; private set; }

        public ContactsListViewModel(INavigationService navigation)
        {
            _navigation = navigation;

            Contacts = new ObservableCollection<Contact>();

            Contacts.Add(new Contact { Name = "Иван", Phone = "123" });
            Contacts.Add(new Contact { Name = "Мария", Phone = "456" });

            EditCommand = new RelayCommand(Edit);
        }

        private void Edit()
        {
            if (SelectedContact != null)
                _navigation.NavigateTo<ContactEditViewModel>(SelectedContact);
        }
    }
}