using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services.Interfaces;
using Taxiturne.ViewModel;

namespace Taxiturne.Tests
{
    public class ConnectUserViewModelTests
    {
        private const string UsernameValide = "hsarrazin";
        private const string PasswordValide = "password123";

        private readonly Mock<IUtilisateurDAL> _userDAL = new Mock<IUtilisateurDAL>();
        private readonly Mock<INavigationService> _navigationService = new Mock<INavigationService>();
        private readonly Mock<ISessionUtilisateurService> _userSessionService = new Mock<ISessionUtilisateurService>();
        private readonly ConnexionViewModel _viewModel;

        public ConnectUserViewModelTests()
        {
            _viewModel = new ConnexionViewModel(
                _userDAL.Object, _navigationService.Object, _userSessionService.Object);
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
        [InlineData("", PasswordValide)]
        [InlineData(UsernameValide, "")]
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
            _viewModel.MotDePasse = PasswordValide;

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
            _userDAL.Setup(d => d.TrouverParNomUtilisateurEtMotDePasse(UsernameValide, PasswordValide))
                    .Returns(utilisateur);
            SaisirIdentifiants(UsernameValide, PasswordValide);

            //act
            _viewModel.SeConnecterCommand.Execute(null);

            //assert
            _userSessionService.VerifySet(s => s.UtilisateurConnecte = utilisateur, Times.Once);
            _navigationService.Verify(n => n.NavigateTo<HomeViewModel>(), Times.Once);
        }

        [Fact]
        public void Execute_IdentifiantsInvalides_AfficheUneErreurSansOuvrirDeSession()
        {
            //arrange
            ConfigurerIdentifiantsInconnus();
            SaisirIdentifiants(UsernameValide, "mauvais");

            //act
            _viewModel.SeConnecterCommand.Execute(null);

            //assert
            Assert.True(_viewModel.HasErrors);
            _userSessionService.VerifySet(s => s.UtilisateurConnecte = It.IsAny<Utilisateur>(), Times.Never);
            _navigationService.Verify(n => n.NavigateTo<HomeViewModel>(), Times.Never);
        }

        [Fact]
        public void CanExecute_ApresEchecEtCorrectionDuNomUtilisateur_EstVrai()
        {
            //arrange
            ConfigurerIdentifiantsInconnus();
            SaisirIdentifiants(UsernameValide, "mauvais");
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
            _userDAL.Setup(d => d.TrouverParNomUtilisateurEtMotDePasse(It.IsAny<string>(), It.IsAny<string>()))
                    .Returns((Utilisateur?)null);
        }
    }
}