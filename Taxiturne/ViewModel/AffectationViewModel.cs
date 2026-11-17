using System.Collections.ObjectModel;
using System.Windows.Input;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class AffectationViewModel : BaseViewModel
    {
        private const string CleErreurAffectation = "Affectation";

        private readonly ICourseDAL _courseDAL;
        private readonly IChauffeurDAL _chauffeurDAL;
        private readonly IAffectationService _affectationService;

        private Course? _courseSelectionnee;
        private Chauffeur? _chauffeurSelectionne;

        public ObservableCollection<Course> CoursesDemandees { get; } = [];
        public ObservableCollection<Chauffeur> ChauffeursDisponibles { get; } = [];

        public Course? CourseSelectionnee
        {
            get => _courseSelectionnee;
            set
            {
                _courseSelectionnee = value;
                ValiderPropriete(nameof(CourseSelectionnee));
                OnPropertyChanged(nameof(CourseSelectionnee));
            }
        }

        public Chauffeur? ChauffeurSelectionne
        {
            get => _chauffeurSelectionne;
            set
            {
                _chauffeurSelectionne = value;
                ValiderPropriete(nameof(ChauffeurSelectionne));
                OnPropertyChanged(nameof(ChauffeurSelectionne));
            }
        }

        public ICommand AffecterCommand { get; }

        public AffectationViewModel(
            ICourseDAL courseDAL,
            IChauffeurDAL chauffeurDAL,
            IAffectationService affectationService)
        {
            _courseDAL = courseDAL;
            _chauffeurDAL = chauffeurDAL;
            _affectationService = affectationService;

            AffecterCommand = new RelayCommand(Affecter, PeutAffecter);

            ChargerListes();
        }

        private bool PeutAffecter()
        {
            throw new NotImplementedException();
        }

        private void Affecter()
        {
            throw new NotImplementedException();
        }

        private void ValiderPropriete(string nomPropriete)
        {
            ClearErrors(CleErreurAffectation);

            switch (nomPropriete)
            {
                case nameof(CourseSelectionnee):
                    if (CourseSelectionnee is null)
                    {
                        AddError(CleErreurAffectation, "Veuillez sélectionner une course.");
                    }
                    break;

                case nameof(ChauffeurSelectionne):
                    if (ChauffeurSelectionne is null)
                    {
                        AddError(CleErreurAffectation, "Veuillez sélectionner un chauffeur.");
                    }
                    break;
            }

            OnPropertyChanged(nameof(ErrorMessages));
        }

        private void ChargerListes()
        {
            throw new NotImplementedException();
        }
    }
}
