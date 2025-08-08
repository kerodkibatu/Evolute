using System;
using Evolute.Simulation;

namespace Evolute.Core
{
    public interface IGenome : ICloneable
    {
        double Fitness { get; set; }
        void Mutate(Random random);
        IGenome Crossover(IGenome other, Random random);
        void EvaluateFitness(IFitnessFunction fitnessFunction);
    }
}


