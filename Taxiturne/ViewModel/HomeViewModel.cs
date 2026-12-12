using System.Windows.Input;
using Taxiturne.Model;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ISessionUtilisateurService _sessionUtilisateurService;

        public Utilisateur? UtilisateurConnecte
        {
            get => _sessionUtilisateurService.UtilisateurConnecte;
        }

        public string MessageDeBienvenue
        {
            get => UtilisateurConnecte == null ? "Bienvenue chère personne inconnue!" : $"Bienvenue {UtilisateurConnecte.Prenom} ({UtilisateurConnecte.Role})!";
        }

        public HomeViewModel(INavigationService navigationService, ISessionUtilisateurService sessionUtilisateurService)
        {
            _navigationService = navigationService;
            _sessionUtilisateurService = sessionUtilisateurService;
            DeconnexionCommand = new RelayCommand(Deconnecter, PeutSeDeconnecter);
            NaviguerVersAffectationCommand = new RelayCommand(NaviguerVersAffectation);
        }

        public ICommand DeconnexionCommand { get; set; }

        private void Deconnecter()
        {
            _sessionUtilisateurService.UtilisateurConnecte = null;
            _navigationService.NavigateTo<ConnexionViewModel>();
        }

        private bool PeutSeDeconnecter()
        {
            return _sessionUtilisateurService.EstUtilisateurConnecte;
        }

        public ICommand NaviguerVersAffectationCommand { get; }

        private void NaviguerVersAffectation()
        {
            _navigationService.NavigateTo<AffectationViewModel>();
        }
    }
}
