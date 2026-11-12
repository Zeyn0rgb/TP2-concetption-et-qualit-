using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.Utils.Services
{
    public class AffectationService : IAffectationService
    {
        private readonly ICourseDAL _courseDAL;
        private readonly IChauffeurDAL _chauffeurDAL;

        public AffectationService(ICourseDAL courseDAL, IChauffeurDAL chauffeurDAL)
        {
            _courseDAL = courseDAL;
            _chauffeurDAL = chauffeurDAL;
        }

        public ResultatAffectation AffecterCourse(Course course, Chauffeur chauffeur)
        {
            throw new NotImplementedException();
        }
    }
}
