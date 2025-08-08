namespace Evolute.Core
{
    public class DefaultCrossover : ICrossoverOperator
    {
        public IGenome Crossover(IGenome parent1, IGenome parent2, Random random)
        {
            return parent1.Crossover(parent2, random);
        }
    }
}


