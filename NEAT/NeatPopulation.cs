using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Evolute.Core;
using Evolute.NEAT.Speciation;
using Evolute.Simulation;
using Evolute.Utilities;

namespace Evolute.NEAT
{
    public sealed class NeatPopulation
    {
        private readonly List<NeatGenome> _genomes;
        private readonly InnovationTracker _innovationTracker;
        private readonly NeatParameters _parameters;
        private readonly Random _random;
        private readonly NeatSpeciation _speciation;

        public NeatPopulation(int size,
                              int inputCount,
                              int outputCount,
                              NeatParameters? parameters = null)
        {
            _parameters = parameters ?? new NeatParameters();
            _innovationTracker = new InnovationTracker();
            _random = Random.Shared;
            _speciation = new NeatSpeciation(_parameters.C1, _parameters.C2, _parameters.C3, _parameters.CompatibilityThreshold);
            _genomes = new List<NeatGenome>(size);
            for (int i = 0; i < size; i++)
            {
                _genomes.Add(new NeatGenome(inputCount, outputCount, _innovationTracker, _parameters));
            }
        }

        public async Task EvolveAsync(IFitnessFunction fitnessFunction, int generations)
        {
            for (int gen = 0; gen < generations; gen++)
            {
                // Evaluate
                await Task.WhenAll(_genomes.Select(g => Task.Run(() => g.EvaluateFitness(fitnessFunction))));

                // Speciate
                var species = _speciation.Speciate(_genomes, _random);

                // Fitness sharing within species
                foreach (var sp in species)
                {
                    foreach (var g in sp.Members)
                    {
                        g.Fitness = g.Fitness / sp.Members.Count;
                    }
                }

                // Sort species members by fitness desc
                foreach (var sp in species)
                {
                    var ordered = sp.Members.OrderByDescending(g => g.Fitness).ToList();
                    // Replace internal list ordering by clearing and re-adding
                    sp.ClearMembersExceptRepresentative();
                    foreach (var g in ordered)
                    {
                        sp.Add(g);
                    }
                }

                // Calculate offspring allocation proportional to species total fitness
                double totalFitness = species.Sum(sp => sp.Members.Sum(g => g.Fitness));
                int targetPop = _parameters.PopulationSize;
                var offspringPerSpecies = new Dictionary<SpeciesGroup<NeatGenome>, int>();
                int assigned = 0;
                foreach (var sp in species)
                {
                    double spFitness = sp.Members.Sum(g => g.Fitness);
                    int count = totalFitness > 0 ? (int)Math.Round((spFitness / totalFitness) * targetPop) : targetPop / Math.Max(1, species.Count);
                    offspringPerSpecies[sp] = count;
                    assigned += count;
                }
                // Adjust rounding discrepancies
                while (assigned > targetPop)
                {
                    var key = offspringPerSpecies.Keys.First();
                    offspringPerSpecies[key] = Math.Max(0, offspringPerSpecies[key] - 1);
                    assigned--;
                }
                while (assigned < targetPop)
                {
                    var key = offspringPerSpecies.Keys.First();
                    offspringPerSpecies[key] = offspringPerSpecies[key] + 1;
                    assigned++;
                }

                // Elitism + reproduction per species
                var nextGen = new List<NeatGenome>(targetPop);
                foreach (var sp in species)
                {
                    int quota = offspringPerSpecies[sp];
                    if (quota <= 0) continue;

                    var ordered = sp.Members.OrderByDescending(g => g.Fitness).ToList();
                    int elites = Math.Min(_parameters.ElitesPerSpecies, ordered.Count);
                    for (int e = 0; e < elites && quota > 0; e++)
                    {
                        nextGen.Add((NeatGenome)ordered[e].Clone());
                        quota--;
                    }

                    // Parents pool: top SurvivalThreshold fraction
                    int survivors = Math.Max(1, (int)Math.Ceiling(ordered.Count * _parameters.SurvivalThreshold));
                    var parentsPool = ordered.Take(survivors).ToList();

                    while (quota > 0)
                    {
                        var parent1 = parentsPool[_random.Next(parentsPool.Count)];
                        NeatGenome parent2;
                        if (_random.NextDouble() < _parameters.InterspeciesMatingRate && species.Count > 1)
                        {
                            // pick a different species
                            var otherSpecies = species[_random.Next(species.Count)];
                            var otherPool = otherSpecies.Members.OrderByDescending(g => g.Fitness).Take(Math.Max(1, (int)Math.Ceiling(otherSpecies.Members.Count * _parameters.SurvivalThreshold))).ToList();
                            parent2 = otherPool[_random.Next(otherPool.Count)];
                        }
                        else
                        {
                            parent2 = parentsPool[_random.Next(parentsPool.Count)];
                        }

                        var child = (NeatGenome)parent1.Crossover(parent2, _random);
                        child.Mutate(_random);
                        nextGen.Add(child);
                        quota--;
                    }
                }

                _genomes.Clear();
                _genomes.AddRange(nextGen);
            }

            // Evaluate final generation
            await Task.WhenAll(_genomes.Select(g => Task.Run(() => g.EvaluateFitness(fitnessFunction))));
        }

        public NeatGenome BestGenome() => _genomes.OrderByDescending(g => g.Fitness).First();
    }
}


