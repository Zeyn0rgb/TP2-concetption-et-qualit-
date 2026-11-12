using System.ComponentModel;
using Taxiturne.Model;

namespace Taxiturne.Utils.Services.Interfaces
{
    public interface ISessionUtilisateurService : INotifyPropertyChanged
    {
        Utilisateur? UtilisateurConnecte { get; set; }

        bool EstUtilisateurConnecte { get; }
    }
}
