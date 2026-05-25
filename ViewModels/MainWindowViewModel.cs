using System.Windows.Input;
using lab_11.Services;

namespace lab_11.ViewModels
{
    public class MainWindowViewModel
    {
        private readonly INavigationService _navigation;

        public INavigationService NavigationService
        {
            get { return _navigation; }
        }

        public ICommand ShowContactsCommand { get; private set; }
        public ICommand ShowAboutCommand { get; private set; }

        public MainWindowViewModel(INavigationService navigation)
        {
            _navigation = navigation;

            ShowContactsCommand = new RelayCommand(ShowContacts);
            ShowAboutCommand = new RelayCommand(ShowAbout);

            _navigation.NavigateTo<ContactsListViewModel>();
        }

        private void ShowContacts()
        {
            _navigation.NavigateTo<ContactsListViewModel>();
        }

        private void ShowAbout()
        {
            _navigation.NavigateTo<AboutViewModel>();
        }
    }
}