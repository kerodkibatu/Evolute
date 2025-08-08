namespace Evolute.Core
{
    public interface ICrossoverOperator
    {
        IGenome Crossover(IGenome parent1, IGenome parent2, Random random);
    }
}


