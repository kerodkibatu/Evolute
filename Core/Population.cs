using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Evolute.Simulation;
using Evolute.Utilities;

namespace Evolute.Core
{
    public class Population<T> where T : IGenome
    {
        private List<T> _genomes;
        private readonly ISelectionStrategy _selection;
        private readonly IMutationOperator _mutation;
        private readonly ICrossoverOperator _crossover;
        private readonly Random _random;

        public Population(int size,
                          Func<Random, T> genomeFactory,
                          ISelectionStrategy selection,
                          IMutationOperator mutation,
                          ICrossoverOperator crossover)
        {
            _genomes = new List<T>(size);
            _selection = selection;
            _mutation = mutation;
            _crossover = crossover;
            _random = Random.Shared;

            for (int i = 0; i < size; i++)
            {
                _genomes.Add(genomeFactory(_random));
            }
        }

        public async Task EvolveAsync(IFitnessFunction fitnessFunction, int generations)
        {
            for (int i = 0; i < generations; i++)
            {
                // Evaluate fitness for all genomes in parallel
                await Task.WhenAll(_genomes.Select(g => Task.Run(() => g.EvaluateFitness(fitnessFunction))));

                // Select parents
                var parents = _selection.Select(_genomes, _random);

                // Create next generation
                var nextGen = new List<T>();
                while (nextGen.Count < _genomes.Count)
                {
                    var parent1 = parents[_random.Next(parents.Count)];
                    var parent2 = parents[_random.Next(parents.Count)];

                    var offspring = (T)_crossover.Crossover(parent1, parent2, _random);
                    _mutation.Mutate(offspring, _random);
                    nextGen.Add(offspring);
                }

                _genomes = nextGen;
            }

            // Evaluate final generation before reporting best genome
            await Task.WhenAll(_genomes.Select(g => Task.Run(() => g.EvaluateFitness(fitnessFunction))));
        }

        public T? BestGenome => _genomes.OrderByDescending(g => g.Fitness).FirstOrDefault();
    }
}


