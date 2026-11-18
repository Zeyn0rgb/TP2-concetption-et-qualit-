using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.Utils.Services
{
    public class AffectationService : IAffectationService
    {
        private readonly ICourseDAL _courseDAL;
        private readonly IChauffeurDAL _chauffeurDAL;

        public AffectationService(ICourseDAL courseDAL, IChauffeurDAL chauffeurDAL)
        {
            _courseDAL = courseDAL;
            _chauffeurDAL = chauffeurDAL;
        }

        public ResultatAffectation AffecterCourse(Course course, Chauffeur chauffeur)
        {
            ResultatAffectation resultat = new ResultatAffectation();

            VerifierEtats(course, chauffeur, resultat);
            VerifierCapacite(course, chauffeur.Vehicule, resultat);
            VerifierExigences(course, chauffeur.Vehicule, resultat);

            if (resultat.AffectationReussie)
            {
                Enregistrer(course, chauffeur);
            }

            return resultat;
        }

        private static void VerifierEtats(Course course, Chauffeur chauffeur, ResultatAffectation resultat)
        {
            if (course.Statut != StatutCourse.Demandee)
            {
                resultat.MessagesErreur.Add("La course n'est pas en attente d'affectation.");
            }

            if (!chauffeur.EstDisponible)
            {
                resultat.MessagesErreur.Add("Le chauffeur n'est pas disponible.");
            }
        }

        private static void VerifierCapacite(Course course, Vehicule vehicule, ResultatAffectation resultat)
        {
            if (vehicule.CategorieId != course.CategorieDemandeeId)
            {
                resultat.MessagesErreur.Add("La catégorie du véhicule ne correspond pas à celle demandée.");
            }

            if (vehicule.Categorie.PassagersMax < course.NombrePassagers)
            {
                resultat.MessagesErreur.Add("Le véhicule ne peut pas accueillir autant de passagers.");
            }

            if (vehicule.Categorie.BagagesMax < course.NombreBagages)
            {
                resultat.MessagesErreur.Add("Le véhicule ne peut pas transporter autant de bagages.");
            }
        }

        private static void VerifierExigences(Course course, Vehicule vehicule, ResultatAffectation resultat)
        {
            if (course.FauteuilRoulant && !vehicule.Categorie.PossedeRampe)
            {
                resultat.MessagesErreur.Add("Le véhicule ne possède pas de rampe d'accès.");
            }

            if (course.AnimalABord && !vehicule.AccepteAnimaux)
            {
                resultat.MessagesErreur.Add("Le véhicule n'accepte pas les animaux.");
            }

            if (course.SiegeEnfantRequis && !vehicule.PossedeSiegeEnfant)
            {
                resultat.MessagesErreur.Add("Le véhicule ne possède pas de siège enfant.");
            }
        }

        private void Enregistrer(Course course, Chauffeur chauffeur)
        {
            course.Statut = StatutCourse.Affectee;
            course.ChauffeurId = chauffeur.Id;
            chauffeur.EstDisponible = false;

            _courseDAL.MettreAJour(course);
            _chauffeurDAL.MettreAJour(chauffeur);
        }
    }
}
