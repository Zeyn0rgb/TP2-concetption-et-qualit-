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
                    ViderToutesLesErreurs();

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
                    ViderToutesLesErreurs();

                }
            }
        }

        public ConnexionViewModel(IUtilisateurDAL utilisateurDAL, INavigationService navigationService, ISessionUtilisateurService sessionUtilisateurService)
        {
            _utilisateurDAL = utilisateurDAL;
            _navigationService = navigationService;
            _sessionUtilisateurService = sessionUtilisateurService;
            SeConnecterCommand = new RelayCommand(SeConnecter);
        }

        public ICommand SeConnecterCommand { get; }


        private void SeConnecter()
        {
            ViderToutesLesErreurs();

            if (!ChampsSontRemplis())
            {
                return;
            }

            Utilisateur? utilisateur = _utilisateurDAL.TrouverParNomUtilisateurEtMotDePasse(NomUtilisateur, MotDePasse);

            if (utilisateur == null)
            {
                AddError(CleErreurIdentifiants, "Nom d'utilisateur ou mot de passe invalide.");
                return;
            }

            _sessionUtilisateurService.UtilisateurConnecte = utilisateur;
            _navigationService.NavigateTo<AffectationViewModel>();
        }

        private bool ChampsSontRemplis()
        {
            ValiderChampRequis(nameof(NomUtilisateur), NomUtilisateur, "Le nom d'utilisateur est manquant.");
            ValiderChampRequis(nameof(MotDePasse), MotDePasse, "Le mot de passe est manquant.");

            return NomUtilisateur.NEstPasVide() && MotDePasse.NEstPasVide();
        }

        private void ValiderChampRequis(string cleErreur, string valeur, string message)
        {
            if (valeur.EstVide())
            {
                AddError(cleErreur, message);
            }
        }

        private void ViderToutesLesErreurs()
        {
            ClearErrors(nameof(NomUtilisateur));
            ClearErrors(nameof(MotDePasse));
            ClearErrors(CleErreurIdentifiants);
        }
    }
}
