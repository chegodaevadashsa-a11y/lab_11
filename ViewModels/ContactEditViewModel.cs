using System.Windows.Input;
using lab_11.Models;
using lab_11.Services;

namespace lab_11.ViewModels
{
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigation;
        private Contact _contact;

        public string EditName
        {
            get { return _contact.Name; }
            set
            {
                _contact.Name = value;
                OnPropertyChanged("EditName");
            }
        }

        public string EditPhone
        {
            get { return _contact.Phone; }
            set
            {
                _contact.Phone = value;
                OnPropertyChanged("EditPhone");
            }
        }

        public ICommand SaveCommand { get; private set; }
        public ICommand CancelCommand { get; private set; }

        public ContactEditViewModel(INavigationService navigation)
        {
            _navigation = navigation;

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        public void OnNavigatedTo(object parameter)
        {
            if (parameter is Contact)
                _contact = (Contact)parameter;
        }

        private void Save()
        {
            _navigation.NavigateTo<ContactsListViewModel>();
        }

        private void Cancel()
        {
            _navigation.NavigateTo<ContactsListViewModel>();
        }
    }
}