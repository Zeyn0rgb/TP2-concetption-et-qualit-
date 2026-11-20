using System.Windows.Input;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly IUtilisateurDAL _utilisateurDAL;
        private readonly INavigationService _navigationService;
        private readonly ISessionUtilisateurService _sessionUtilisateurService;

        public Utilisateur UtilisateurConnecte
        {
            get => _sessionUtilisateurService.UtilisateurConnecte;
        }

        public string MessageDeBienvenue
        {
            get => UtilisateurConnecte == null ? "Bienvenue chère personne inconnue!" : $"Bienvenue {UtilisateurConnecte.Prenom} ({UtilisateurConnecte.Role})!";
        }

        public HomeViewModel(IUtilisateurDAL utilisateurDAL, INavigationService navigationService, ISessionUtilisateurService sessionUtilisateurService)
        {
            _utilisateurDAL = utilisateurDAL;
            _navigationService = navigationService;
            _sessionUtilisateurService = sessionUtilisateurService;
            DeconnexionCommand = new RelayCommand(Deconnecter, PeutSeDeconnecter);
            NaviguerVersAffectationCommand = new RelayCommand(NaviguerVersAffectation);

        }

        // Commande pour la déconnexion
        public ICommand DeconnexionCommand { get; set; }

        // Méthode pour gérer la déconnexion de l'utilisateur
        private void Deconnecter()
        {
            _sessionUtilisateurService.UtilisateurConnecte = null;
            _navigationService.NavigateTo<ConnexionViewModel>();
        }

        // Vérifie si la commande de déconnexion peut être exécutée
        private bool PeutSeDeconnecter()
        {
            return _sessionUtilisateurService.EstUtilisateurConnecte;
        }

        public ICommand NaviguerVersAffectationCommand { get; }

        // dans le constructeur

        private void NaviguerVersAffectation()
        {
            _navigationService.NavigateTo<AffectationViewModel>();
        }
    }
}
