using Evolute.Core;

namespace Evolute.Simulation
{
    public interface IFitnessFunction
    {
        double Evaluate(IGenome genome);
    }
}


