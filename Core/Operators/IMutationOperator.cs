namespace Evolute.Core
{
    public interface IMutationOperator
    {
        void Mutate(IGenome genome, System.Random random);
    }
}


