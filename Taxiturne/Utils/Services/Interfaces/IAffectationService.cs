using Taxiturne.Model;

namespace Taxiturne.Utils.Services.Interfaces
{
    public interface IAffectationService
    {
        ResultatAffectation AffecterCourse(Course course, Chauffeur chauffeur);
    }
}
