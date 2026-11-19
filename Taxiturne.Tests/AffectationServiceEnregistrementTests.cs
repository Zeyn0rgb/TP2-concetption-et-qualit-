using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services;

namespace Taxiturne.Tests
{
    public class AffectationServiceEnregistrementTests : AffectationServiceReglesTests
    {
        [Fact]
        public void AffecterCourse_Reussite_EnregistreLaCourse()
        {
            Affecter();

            MockCourseDAL.Verify(dal => dal.MettreAJour(CourseAAffecter), Times.Once());
        }



        [Fact]
        public void AffecterCourse_Reussite_EnregistreLeChauffeur()
        {
            Affecter();

            MockChauffeurDAL.Verify(dal => dal.MettreAJour(ChauffeurChoisi), Times.Once());
        }

        [Fact]
        public void AffecterCourse_Reussite_PasseLaCourseAAffectee()
        {
            Affecter();

            Assert.Equal(StatutCourse.Affectee, CourseAAffecter.Statut);
        }

        [Fact]
        public void AffecterCourse_Reussite_AssigneLeChauffeurALaCourse()
        {
            Affecter();

            Assert.Equal(ChauffeurChoisi.Id, CourseAAffecter.ChauffeurId);
        }

        [Fact]
        public void AffecterCourse_Reussite_RendLeChauffeurIndisponible()
        {
            Affecter();

            Assert.False(ChauffeurChoisi.EstDisponible);
        }

        [Fact]
        public void AffecterCourse_Refus_NEnregistrePasLaCourse()
        {
            RendreLaCourseIncompatible();

            Affecter();

            MockCourseDAL.Verify(dal => dal.MettreAJour(It.IsAny<Course>()), Times.Never());
        }

        [Fact]
        public void AffecterCourse_Refus_NEnregistrePasLeChauffeur()
        {
            RendreLaCourseIncompatible();

            Affecter();

            MockChauffeurDAL.Verify(dal => dal.MettreAJour(It.IsAny<Chauffeur>()), Times.Never());
        }

        [Fact]
        public void AffecterCourse_Refus_LaisseLaCourseDemandee()
        {
            RendreLaCourseIncompatible();

            Affecter();

            Assert.Equal(StatutCourse.Demandee, CourseAAffecter.Statut);
        }

        private void RendreLaCourseIncompatible()
        {
            CourseAAffecter.AnimalABord = true;
        }
    }
}

