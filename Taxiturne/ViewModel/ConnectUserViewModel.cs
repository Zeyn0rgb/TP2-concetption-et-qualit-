using System.Windows.Input;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class ConnectUserViewModel : BaseViewModel
    {
        private const string CredentialsErrorKey = "Credentials";
        private const int MinimumUsernameLength = 2;

        private readonly IUserDAL _userDAL;
        private readonly INavigationService _navigationService;
        private readonly IUserSessionService _userSessionService;

        private string _username = string.Empty;
        private string _password = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged(nameof(Username));
                    ValidateUsername();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));
                    ValidatePassword();
                }
            }
        }

        public ConnectUserViewModel(IUserDAL userDAL, INavigationService navigationService, IUserSessionService userSessionService)
        {
            _userDAL = userDAL;
            _navigationService = navigationService;
            _userSessionService = userSessionService;
            ConnectCommand = new RelayCommand(Connect, CanConnect);
        }

        public ICommand ConnectCommand { get; }

        private void Connect()
        {
            User? user = _userDAL.FindByUsernameAndPassword(Username, Password);
            if (user != null)
            {
                _userSessionService.ConnectedUser = user;
                _navigationService.NavigateTo<HomeViewModel>();
            }
            else
            {
                AddError(CredentialsErrorKey, "Utilisateur ou mot de passe invalide.");
            }
        }

        private bool CanConnect()
        {
            bool allRequiredFieldsAreEntered = Username.NotEmpty() && Password.NotEmpty();
            return !HasErrors && allRequiredFieldsAreEntered;
        }

        private void ValidateUsername()
        {
            ClearErrors(CredentialsErrorKey);
            ClearErrors(nameof(Username));

            if (Username.Empty())
            {
                AddError(nameof(Username), "Le nom d'utilisateur est requis.");
            }
            else if (Username.Length < MinimumUsernameLength)
            {
                AddError(nameof(Username),
                    $"Le nom d'utilisateur doit contenir au moins {MinimumUsernameLength} caractères.");
            }
        }

        private void ValidatePassword()
        {
            ClearErrors(CredentialsErrorKey);
            ClearErrors(nameof(Password));

            if (Password.Empty())
            {
                AddError(nameof(Password), "Le mot de passe est requis.");
            }
        }
    }
}
