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

            if (course.Statut != StatutCourse.Demandee)
            {
                resultat.MessagesErreur.Add("La course n'est pas en attente d'affectation.");
            }

            if (!chauffeur.EstDisponible)
            {
                resultat.MessagesErreur.Add("Le chauffeur n'est pas disponible.");
            }

            if (chauffeur.Vehicule.CategorieId != course.CategorieDemandeeId)
            {
                resultat.MessagesErreur.Add("La catégorie du véhicule ne correspond pas à celle demandée.");
            }

            if (chauffeur.Vehicule.Categorie.PassagersMax < course.NombrePassagers)
            {
                resultat.MessagesErreur.Add("Le véhicule ne peut pas accueillir autant de passagers.");
            }

            if (chauffeur.Vehicule.Categorie.BagagesMax < course.NombreBagages)
            {
                resultat.MessagesErreur.Add("Le véhicule ne peut pas transporter autant de bagages.");
            }

            if (course.FauteuilRoulant && !chauffeur.Vehicule.Categorie.PossedeRampe)
            {
                resultat.MessagesErreur.Add("Le véhicule ne possède pas de rampe d'accès.");
            }

            if (course.AnimalABord && !chauffeur.Vehicule.AccepteAnimaux)
            {
                resultat.MessagesErreur.Add("Le véhicule n'accepte pas les animaux.");
            }

            if (course.SiegeEnfantRequis && !chauffeur.Vehicule.PossedeSiegeEnfant)
            {
                resultat.MessagesErreur.Add("Le véhicule ne possède pas de siège enfant.");
            }

            if (!resultat.AffectationReussie)
            {
                return resultat;
            }

            return resultat; // temporaire
        }
    }
}
