using System.Collections.Generic;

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
