using System.ComponentModel;
using System.Runtime.CompilerServices;
using Taxiturne.Utils.Services.Interfaces;
using Taxiturne.Model;

namespace Taxiturne.Utils.Services
{
    public class SessionUtilisateurService : ISessionUtilisateurService
    {
        private Utilisateur? _utilisateurConnecte;
        public Utilisateur? UtilisateurConnecte
        {
            get => _utilisateurConnecte;
            set
            {
                _utilisateurConnecte = value;
                OnPropertyChanged(nameof(UtilisateurConnecte));
                OnPropertyChanged(nameof(EstUtilisateurConnecte));
                OnPropertyChanged(nameof(EstUtilisateurDeconnecte));
            }
        }

        public bool EstUtilisateurConnecte
        {
            get => _utilisateurConnecte != null;
        }
        public bool EstUtilisateurDeconnecte
        {
            get => _utilisateurConnecte == null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
