using System.Collections.Generic;

namespace Evolute.Core
{
    public interface ISelectionStrategy
    {
        List<T> Select<T>(IReadOnlyList<T> population, Random random) where T : IGenome;
    }
}


