using System.Collections.Generic;
using System.Linq;

namespace Taxiturne.Model
{
    public class ResultatAffectation
    {
        public List<string> MessagesErreur { get; } = [];

        public bool AffectationReussie
        {
            get => MessagesErreur.Count == 0;
        }
    }
}
