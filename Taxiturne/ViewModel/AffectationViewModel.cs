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
                ValiderPropriete();
                OnPropertyChanged(nameof(CourseSelectionnee));
            }
        }

        public Chauffeur? ChauffeurSelectionne
        {
            get => _chauffeurSelectionne;
            set
            {
                _chauffeurSelectionne = value;
                ValiderPropriete();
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
            return CourseSelectionnee is not null
                && ChauffeurSelectionne is not null;
        }

        private void Affecter()
        {
            if (CourseSelectionnee is not null && ChauffeurSelectionne is not null)
            {
                ResultatAffectation resultat = _affectationService.AffecterCourse(
                    CourseSelectionnee,
                    ChauffeurSelectionne);

                if (resultat.AffectationReussie)
                {
                    ChargerListes();
                }
                else
                {
                    foreach (string message in resultat.MessagesErreur)
                    {
                        AddError(CleErreurAffectation, message);
                    }
                }
            }
        }

        private void ValiderPropriete()
        {
            ClearErrors(CleErreurAffectation);

            if (CourseSelectionnee is null)
            {
                AddError(CleErreurAffectation, "Veuillez sélectionner une course.");
            }

            if (ChauffeurSelectionne is null)
            {
                AddError(CleErreurAffectation, "Veuillez sélectionner un chauffeur.");
            }

            OnPropertyChanged(nameof(ErrorMessages));
        }

        private void ChargerListes()
        {
            CoursesDemandees.Clear();

            foreach (Course course in _courseDAL.ObtenirCoursesDemandees())
            {
                CoursesDemandees.Add(course);
            }

            ChauffeursDisponibles.Clear();

            foreach (Chauffeur chauffeur in _chauffeurDAL.ObtenirChauffeursDisponibles())
            {
                ChauffeursDisponibles.Add(chauffeur);
            }
        }
    }
}
