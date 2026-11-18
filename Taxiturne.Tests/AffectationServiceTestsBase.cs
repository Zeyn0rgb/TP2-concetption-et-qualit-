using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services;

namespace Taxiturne.Tests
{
    public abstract class AffectationServiceTestsBase
    {
        private const int IdCategorie = 1;
        private const int IdChauffeur = 7;
        private const int CapaciteMaximale = 4;

        protected readonly Mock<ICourseDAL> MockCourseDAL = new Mock<ICourseDAL>();
        protected readonly Mock<IChauffeurDAL> MockChauffeurDAL = new Mock<IChauffeurDAL>();
        protected readonly CategorieVehicule Categorie;
        protected readonly Course CourseAAffecter;
        protected readonly Chauffeur ChauffeurChoisi;
        private readonly AffectationService _service;

        protected AffectationServiceTestsBase()
        {
            Categorie = CreerCategorie();
            CourseAAffecter = CreerCourse();
            ChauffeurChoisi = CreerChauffeur();
            _service = new AffectationService(MockCourseDAL.Object, MockChauffeurDAL.Object);
        }

        protected ResultatAffectation Affecter()
        {
            return _service.AffecterCourse(CourseAAffecter, ChauffeurChoisi);
        }

        private static CategorieVehicule CreerCategorie()
        {
            return new CategorieVehicule
            {
                Id = IdCategorie,
                PassagersMax = CapaciteMaximale,
                BagagesMax = CapaciteMaximale
            };
        }

        private Course CreerCourse()
        {
            return new Course
            {
                CategorieDemandeeId = Categorie.Id,
                CategorieDemandee = Categorie,
                NombrePassagers = 1,
                Statut = StatutCourse.Demandee
            };
        }

        private Chauffeur CreerChauffeur()
        {
            return new Chauffeur
            {
                Id = IdChauffeur,
                EstDisponible = true,
                Vehicule = new Vehicule { CategorieId = Categorie.Id, Categorie = Categorie }
            };
        }
    }
}