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
        public void CanExecute_ChampsJamaisRemplis_EstFaux()
        {
            //arrange (le ViewModel est créé dans le constructeur, aucun champ n'est rempli)

            //act
            bool peutSeConnecter = _viewModel.SeConnecterCommand.CanExecute(null);

            //assert
            Assert.False(peutSeConnecter);
        }

        [Theory]
        [InlineData("", MotDePasseValide)]
        [InlineData(NomUtilisateurValide, "")]
        public void CanExecute_ChampRequisManquant_EstFaux(string username, string password)
        {
            //arrange
            _viewModel.NomUtilisateur = username;
            _viewModel.MotDePasse = password;

            //act
            bool peutSeConnecter = _viewModel.SeConnecterCommand.CanExecute(null);

            //assert
            Assert.False(peutSeConnecter);
        }

        [Theory]
        [InlineData("a", false)]
        [InlineData("ab", true)]
        public void CanExecute_LongueurDuNomUtilisateur_RespecteLeMinimum(string username, bool attendu)
        {
            //arrange
            _viewModel.NomUtilisateur = username;
            _viewModel.MotDePasse = MotDePasseValide;

            //act
            bool peutSeConnecter = _viewModel.SeConnecterCommand.CanExecute(null);

            //assert
            Assert.Equal(attendu, peutSeConnecter);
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
            _navigationService.Verify(n => n.NavigateTo<HomeViewModel>(), Times.Once);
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
            _navigationService.Verify(n => n.NavigateTo<HomeViewModel>(), Times.Never);
        }

        [Fact]
        public void CanExecute_ApresEchecEtCorrectionDuNomUtilisateur_EstVrai()
        {
            //arrange
            ConfigurerIdentifiantsInconnus();
            SaisirIdentifiants(NomUtilisateurValide, "mauvais");
            _viewModel.SeConnecterCommand.Execute(null);

            //act
            _viewModel.NomUtilisateur = "mtremblay";

            //assert
            Assert.True(_viewModel.SeConnecterCommand.CanExecute(null));
        }

        private void SaisirIdentifiants(string username, string password)
        {
            _viewModel.NomUtilisateur = username;
            _viewModel.MotDePasse = password;
        }

        private void ConfigurerIdentifiantsInconnus()
        {
            _utilisateurDAL.Setup(d => d.TrouverParNomUtilisateurEtMotDePasse(It.IsAny<string>(), It.IsAny<string>()))
                    .Returns((Utilisateur?)null);
        }
    }
}