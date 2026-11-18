using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services.Interfaces;
using Taxiturne.ViewModel;

namespace Taxiturne.Tests
{
    public class ConnexionUtilisateurViewModelTests
    {
        private const string NomUtilisateurValide = "hsarrazin";
        private const string MotDePasseValide = "password123";
        private const string MessageNomManquant = "Le nom d'utilisateur est manquant.";
        private const string MessageMotDePasseManquant = "Le mot de passe est manquant.";
        private const string MessageIdentifiantsInvalides = "Nom d'utilisateur ou mot de passe invalide.";


        private readonly Mock<IUtilisateurDAL> _utilisateurDAL = new Mock<IUtilisateurDAL>();
        private readonly Mock<INavigationService> _navigationService = new Mock<INavigationService>();
        private readonly Mock<ISessionUtilisateurService> _sessionUtilisateurService = new Mock<ISessionUtilisateurService>();
        private readonly ConnexionViewModel _viewModel;

        public ConnexionUtilisateurViewModelTests()
        {
            _viewModel = new ConnexionViewModel(
                _utilisateurDAL.Object, _navigationService.Object, _sessionUtilisateurService.Object);
        }

        [Fact]
        public void Execute_ChampsJamaisRemplis_AfficheUneErreur()
        {
            //arrange (le ViewModel est créé dans le constructeur, aucun champ n'est rempli)

            //act
            _viewModel.SeConnecterCommand.Execute(null);

            //assert
            Assert.True(_viewModel.HasErrors);
        }

        [Theory]
        [InlineData("", MotDePasseValide, MessageNomManquant)]
        [InlineData("   ", MotDePasseValide, MessageNomManquant)]
        [InlineData(NomUtilisateurValide, "", MessageMotDePasseManquant))]
        [InlineData(NomUtilisateurValide, "   ", MessageMotDePasseManquant)]

        public void Execute_ChampRequisManquant_AfficheLeMessageDuChampManquant(string utilisateur, string motDePasse, string messageAttendu)
        {
            SaisirIdentifiants(utilisateur, motDePasse);


            //act
            _viewModel.SeConnecterCommand.Execute(null);

            //assert
            Assert.Contains(messageAttendu, _viewModel.ErrorMessages);

        }


        // Sûrement à supprimer, à voir avec le prof
        //[Theory]
        //[InlineData("a", false)]
        //[InlineData("ab", true)]
        //public void CanExecute_LongueurDuNomUtilisateur_RespecteLeMinimum(string username, bool attendu)
        //{
        //    //arrange
        //    _viewModel.NomUtilisateur = username;
        //    _viewModel.MotDePasse = MotDePasseValide;

        //    //act
        //    bool peutSeConnecter = _viewModel.SeConnecterCommand.CanExecute(null);

        //    //assert
        //    Assert.Equal(attendu, peutSeConnecter);
        //}

        [Fact]
        public void Execute_ChampRequisManquant_NeCherchePasLUtilisateur()
        {
            //arrange
            SaisirIdentifiants(string.Empty, MotDePasseValide);

            //act
            _viewModel.SeConnecterCommand.Execute(null);

            //assert
            _utilisateurDAL.Verify(
                d => d.TrouverParNomUtilisateurEtMotDePasse(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Execute_IdentifiantsValides_OuvreLaSessionEtNavigue()
        {
            //arrange
            Utilisateur utilisateur = new Utilisateur();
            _utilisateurDAL.Setup(d => d.TrouverParNomUtilisateurEtMotDePasse(NomUtilisateurValide, MotDePasseValide))
                    .Returns(utilisateur);
            SaisirIdentifiants(NomUtilisateurValide, MotDePasseValide);

            //act
            _viewModel.SeConnecterCommand.Execute(null);

            //assert
            _sessionUtilisateurService.VerifySet(s => s.UtilisateurConnecte = utilisateur, Times.Once);
            _navigationService.Verify(n => n.NavigateTo<AffectationViewModel>(), Times.Once);
        }

        [Fact]
        public void Execute_IdentifiantsInvalides_AfficheUneErreurSansOuvrirDeSession()
        {
            //arrange
            ConfigurerIdentifiantsInconnus();
            SaisirIdentifiants(NomUtilisateurValide, "mauvais");

            //act
            _viewModel.SeConnecterCommand.Execute(null);

            //assert
            Assert.True(_viewModel.HasErrors);
            _sessionUtilisateurService.VerifySet(s => s.UtilisateurConnecte = It.IsAny<Utilisateur>(), Times.Never);
            _navigationService.Verify(n => n.NavigateTo<AffectationViewModel>(), Times.Never);
        }

        [Fact]
        public void ModifierLeNomUtilisateur_ApresEchecEt_EffaceLesErreurs()
        {
            //arrange
            ConfigurerIdentifiantsInconnus();
            SaisirIdentifiants(NomUtilisateurValide, "mauvais");
            _viewModel.SeConnecterCommand.Execute(null);

            //act
            _viewModel.NomUtilisateur = "mtremblay";

            //assert
            Assert.False(_viewModel.HasErrors);
        }

        private void SaisirIdentifiants(string utilisateur, string motDePasse)
        {
            _viewModel.NomUtilisateur = utilisateur;
            _viewModel.MotDePasse = motDePasse;
        }

        private void ConfigurerIdentifiantsInconnus()
        {
            _utilisateurDAL.Setup(d => d.TrouverParNomUtilisateurEtMotDePasse(It.IsAny<string>(), It.IsAny<string>()))
                    .Returns((Utilisateur?)null);
        }
    }
}