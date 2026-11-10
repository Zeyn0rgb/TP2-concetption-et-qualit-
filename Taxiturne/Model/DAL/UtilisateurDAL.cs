using Taxiturne.Model.Interfaces;

namespace Taxiturne.Model.DAL
{
    public class UtilisateurDAL : IUtilisateurDAL
    {
        private readonly ApplicationDbContext _contexte;

        public UtilisateurDAL(ApplicationDbContext contexte)
        {
            _contexte = contexte;
        }

        public Utilisateur? TrouverParNomUtilisateurEtMotDePasse(string nomUtilisateur, string motDePasse)
        {
            return _contexte.Users.FirstOrDefault(utilisateur => utilisateur.NomUtilisateur == nomUtilisateur && utilisateur.MotDePasse == motDePasse);
        }
    }
}
