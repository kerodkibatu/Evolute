using System;
using System.Collections.Generic;
using System.Linq;
using Evolute.Utilities;

namespace Evolute.Core
{
    public class TournamentSelection : ISelectionStrategy
    {
        private readonly int _tournamentSize;

        public TournamentSelection(int tournamentSize)
        {
            if (tournamentSize <= 0) throw new ArgumentOutOfRangeException(nameof(tournamentSize));
            _tournamentSize = tournamentSize;
        }

        public List<T> Select<T>(IReadOnlyList<T> population, System.Random random) where T : IGenome
        {
            var parents = new List<T>(population.Count);
            for (int i = 0; i < population.Count; i++)
            {
                var competitors = new List<T>(_tournamentSize);
                for (int k = 0; k < _tournamentSize; k++)
                {
                    competitors.Add(population[random.Next(population.Count)]);
                }

                var winner = competitors.OrderByDescending(g => g.Fitness).First();
                parents.Add(winner);
            }
            return parents;
        }
    }
}


