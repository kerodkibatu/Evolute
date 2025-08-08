namespace Evolute.Core
{
    public class DefaultMutation : IMutationOperator
    {
        public void Mutate(IGenome genome, System.Random random)
        {
            genome.Mutate(random);
        }
    }
}


