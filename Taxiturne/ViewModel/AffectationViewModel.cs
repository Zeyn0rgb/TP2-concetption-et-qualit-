using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class AffectationViewModel : BaseViewModel
    {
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
                OnPropertyChanged(nameof(CourseSelectionnee));
            }
        }

        public Chauffeur? ChauffeurSelectionne
        {
            get => _chauffeurSelectionne;
            set
            {
                _chauffeurSelectionne = value;
                OnPropertyChanged(nameof(ChauffeurSelectionne));
            }
        }
    }
}
