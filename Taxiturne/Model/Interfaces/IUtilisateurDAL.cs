using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taxiturne.Model.Interfaces
{
    public interface IUtilisateurDAL
    {
        Utilisateur? TrouverParNomUtilisateurEtMotDePasse(string nomUtilisateur, string motDePasse);
    }
}
