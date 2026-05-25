using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace lab_11.Services
{
    public class NavigationService : ViewModels.ObservableObject, INavigationService
    {
        private readonly IServiceProvider _provider;
        private object _currentViewModel;

        public NavigationService(IServiceProvider provider)
        {
            _provider = provider;
        }

        public object CurrentViewModel
        {
            get => _currentViewModel;
            private set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        public void NavigateTo<TViewModel>(object parameter = null)
            where TViewModel : class
        {
            var vm = _provider.GetRequiredService<TViewModel>();

            if (vm is INavigationAware aware)
                aware.OnNavigatedTo(parameter);

            CurrentViewModel = vm;
        }
    }
}
