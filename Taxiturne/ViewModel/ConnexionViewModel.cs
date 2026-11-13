using System.Windows.Input;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class ConnexionViewModel : BaseViewModel
    {
        private const string CleErreurIdentifiants = "Identifiants";
        private const int LongueurMinimaleNomUtilisateur = 2;

        private readonly IUtilisateurDAL _utilisateurDAL;
        private readonly INavigationService _navigationService;
        private readonly ISessionUtilisateurService _sessionUtilisateurService;

        private string _nomUtilisateur = string.Empty;
        private string _motDePasse = string.Empty;

        public string NomUtilisateur
        {
            get => _nomUtilisateur;
            set
            {
                if (_nomUtilisateur != value)
                {
                    _nomUtilisateur = value;
                    OnPropertyChanged(nameof(NomUtilisateur));
                    ValiderNomUtilisateur();
                }
            }
        }

        public string MotDePasse
        {
            get => _motDePasse;
            set
            {
                if (_motDePasse != value)
                {
                    _motDePasse = value;
                    OnPropertyChanged(nameof(MotDePasse));
                    ValiderMotDePasse();
                }
            }
        }

        public ConnexionViewModel(IUtilisateurDAL utilisateurDAL, INavigationService navigationService, ISessionUtilisateurService sessionUtilisateurService)
        {
            _utilisateurDAL = utilisateurDAL;
            _navigationService = navigationService;
            _sessionUtilisateurService = sessionUtilisateurService;
            SeConnecterCommand = new RelayCommand(SeConnecter, PeutSeConnecter);
        }

        public ICommand SeConnecterCommand { get; }

        private void SeConnecter()
        {
            Utilisateur? utilisateur = _utilisateurDAL.TrouverParNomUtilisateurEtMotDePasse(NomUtilisateur, MotDePasse);
            if (utilisateur != null)
            {
                _sessionUtilisateurService.UtilisateurConnecte = utilisateur;
                _navigationService.NavigateTo<HomeViewModel>();
            }
            else
            {
                AddError(CleErreurIdentifiants, "Utilisateur ou mot de passe invalide.");
            }
        }

        private bool PeutSeConnecter()
        {
            bool tousLesChampsSontRemplis = NomUtilisateur.NEstPasVide() && MotDePasse.NEstPasVide();
            return !HasErrors && tousLesChampsSontRemplis;
        }

        private void ValiderNomUtilisateur()
        {
            ClearErrors(CleErreurIdentifiants);
            ClearErrors(nameof(NomUtilisateur));

            if (NomUtilisateur.EstVide())
            {
                AddError(nameof(NomUtilisateur), "Le nom d'utilisateur est requis.");
            }
            else if (NomUtilisateur.Length < LongueurMinimaleNomUtilisateur)
            {
                AddError(nameof(NomUtilisateur),
                    $"Le nom d'utilisateur doit contenir au moins {LongueurMinimaleNomUtilisateur} caractères.");
            }
        }

        private void ValiderMotDePasse()
        {
            ClearErrors(CleErreurIdentifiants);
            ClearErrors(nameof(MotDePasse));

            if (MotDePasse.EstVide())
            {
                AddError(nameof(MotDePasse), "Le mot de passe est requis.");
            }
        }


    }
}
