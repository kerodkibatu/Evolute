using System;
using System.Collections.Generic;
using System.Linq;
using Evolute.Utilities;

namespace Evolute.NEAT.Speciation
{
    public sealed class SpeciesGroup<T>
    {
        public T Representative { get; private set; }
        private readonly List<T> _members;
        public IReadOnlyList<T> Members => _members;
        public double AdjustedFitness { get; set; }
        public int StagnantGenerations { get; set; }

        public SpeciesGroup(T representative)
        {
            Representative = representative;
            _members = new List<T> { representative };
        }

        public void ClearMembersExceptRepresentative()
        {
            _members.Clear();
            _members.Add(Representative);
        }

        public void Add(T genome)
        {
            _members.Add(genome);
        }
    }

    public interface ISpeciationStrategy<T>
    {
        double Distance(T a, T b);
        List<SpeciesGroup<T>> Speciate(IEnumerable<T> genomes, System.Random random);
    }
}


