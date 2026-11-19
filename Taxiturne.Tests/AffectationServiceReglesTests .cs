using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services.Interfaces;
using Taxiturne.ViewModel;

namespace Taxiturne.Tests
{
    public class AffectationServiceReglesTests : AffectationServiceTestsBase
    {
        [Fact]
        public void AffecterCourse_CourseEtChauffeurCompatibles_Reussit()
        {
            ResultatAffectation resultat = Affecter();

            Assert.True(resultat.AffectationReussie);
        }

        [Theory]
        [InlineData(StatutCourse.Demandee, true)]
        [InlineData(StatutCourse.Affectee, false)]
        [InlineData(StatutCourse.Annulee, false)]
        public void AffecterCourse_StatutDeLaCourse_SeulementDemandeeEstAcceptee(StatutCourse statut, bool reussiteAttendue)
        {
            CourseAAffecter.Statut = statut;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(reussiteAttendue, resultat.AffectationReussie);
        }


        [Theory]
        [InlineData(true, true)]
        [InlineData(false, false)]
        public void AffecterCourse_DisponibiliteDuChauffeur_RefuseUnChauffeurIndisponible(bool estDisponible, bool reussiteAttendue)
        {
            ChauffeurChoisi.EstDisponible = estDisponible;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(reussiteAttendue, resultat.AffectationReussie);
        }

        [Fact]
        public void AffecterCourse_CategorieDifferenteDeCelleDemandee_EstRefusee()
        {
            ChauffeurChoisi.Vehicule.CategorieId = 2;

            ResultatAffectation resultat = Affecter();

            Assert.False(resultat.AffectationReussie);
        }

        [Theory]
        [InlineData(3, true)]
        [InlineData(4, true)]
        [InlineData(5, false)]
        public void AffecterCourse_NombreDePassagers_RespecteLeMaximumDeLaCategorie(int passagers, bool reussiteAttendue)
        {
            CourseAAffecter.NombrePassagers = passagers;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(reussiteAttendue, resultat.AffectationReussie);
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(4, true)]
        [InlineData(5, false)]
        public void AffecterCourse_NombreDeBagages_RespecteLeMaximumDeLaCategorie(int bagages, bool reussiteAttendue)
        {
            CourseAAffecter.NombreBagages = bagages;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(reussiteAttendue, resultat.AffectationReussie);
        }

        [Theory]
        [InlineData(true, true, true)]
        [InlineData(true, false, false)]
        [InlineData(false, false, true)]
        [InlineData(false, true, true)]
        public void AffecterCourse_FauteuilRoulant_ExigeUneRampeSeulementSiDemande(bool fauteuilRoulant, bool possedeRampe, bool reussiteAttendue)
        {
            CourseAAffecter.FauteuilRoulant = fauteuilRoulant;
            Categorie.PossedeRampe = possedeRampe;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(reussiteAttendue, resultat.AffectationReussie);
        }

        [Theory]
        [InlineData(true, true, true)]
        [InlineData(true, false, false)]
        [InlineData(false, false, true)]
        [InlineData(false, true, true)]
        public void AffecterCourse_Animal_ExigeUnVehiculeQuiAccepteLesAnimauxSeulementSiDemande(bool animalABord, bool accepteAnimaux, bool reussiteAttendue)
        {
            CourseAAffecter.AnimalABord = animalABord;
            ChauffeurChoisi.Vehicule.AccepteAnimaux = accepteAnimaux;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(reussiteAttendue, resultat.AffectationReussie);
        }

        [Theory]
        [InlineData(true, true, true)]
        [InlineData(true, false, false)]
        [InlineData(false, false, true)]
        [InlineData(false, true, true)]
        public void AffecterCourse_SiegeEnfant_ExigeUnSiegeSeulementSiDemande(bool siegeRequis, bool possedeSiege, bool reussiteAttendue)
        {
            CourseAAffecter.SiegeEnfantRequis = siegeRequis;
            ChauffeurChoisi.Vehicule.PossedeSiegeEnfant = possedeSiege;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(reussiteAttendue, resultat.AffectationReussie);
        }

        [Fact]
        public void AffecterCourse_PlusieursReglesNonRespectees_AfficheChaqueMotif()
        {
            CourseAAffecter.NombrePassagers = 5;
            CourseAAffecter.NombreBagages = 5;

            ResultatAffectation resultat = Affecter();

            Assert.Equal(2, resultat.MessagesErreur.Count);
        }
    }

}

