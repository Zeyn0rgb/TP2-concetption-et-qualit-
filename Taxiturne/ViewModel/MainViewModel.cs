using System.Windows.Input;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ISessionUtilisateurService _sessionUtilisateurService;

        public INavigationService NavigationService
        {
            get => _navigationService;
        }

        public ISessionUtilisateurService SessionUtilisateurService
        {
            get => _sessionUtilisateurService;
        }

        public ICommand NavigateToConnectUserViewCommand { get; set; }
        public ICommand NavigateToHomeViewCommand { get; set; }

        public ICommand DisconnectCommand { get; }

        private void Disconnect()
        {
            _sessionUtilisateurService.UtilisateurConnecte = null;
            _navigationService.NavigateTo<ConnexionViewModel>();
        }

        public ICommand NavigateToAffectationViewCommand { get; }

       

        public MainViewModel(INavigationService navigationService, ISessionUtilisateurService sessionUtilisateurService)
        {
            _navigationService = navigationService;
            _sessionUtilisateurService = sessionUtilisateurService;

            NavigateToConnectUserViewCommand = new RelayCommand(() => NavigationService.NavigateTo<ConnexionViewModel>());
            NavigateToHomeViewCommand = new RelayCommand(() => NavigationService.NavigateTo<HomeViewModel>());
            DisconnectCommand = new RelayCommand(Disconnect, () => SessionUtilisateurService.EstUtilisateurConnecte);

            NavigationService.NavigateTo<HomeViewModel>();

            NavigateToAffectationViewCommand = new RelayCommand(() => NavigationService.NavigateTo<AffectationViewModel>());

            NavigationService.NavigateTo<ConnexionViewModel>();
        }
    }
}
