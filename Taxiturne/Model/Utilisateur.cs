namespace Taxiturne.Model
{
    public class Utilisateur
    {
        public int Id { get; set; }

        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        public string NomUtilisateur { get; set; } = string.Empty;

        public string MotDePasse { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty; // "Administrateur" ou "Repartiteur"
    }
}
