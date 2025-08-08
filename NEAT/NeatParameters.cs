namespace Evolute.NEAT
{
    public sealed class NeatParameters
    {
        // Population
        public int PopulationSize { get; init; } = 200;
        public int ElitesPerSpecies { get; init; } = 1;
        public double SurvivalThreshold { get; init; } = 0.2; // top fraction allowed to reproduce
        public double InterspeciesMatingRate { get; init; } = 0.01;

        // Compatibility distance
        public double C1 { get; init; } = 1.0; // excess
        public double C2 { get; init; } = 1.0; // disjoint
        public double C3 { get; init; } = 0.4; // weight delta
        public double CompatibilityThreshold { get; set; } = 3.0; // may be adapted over time

        // Mutation rates
        public double WeightPerturbRate { get; init; } = 0.9;
        public double WeightReplaceRate { get; init; } = 0.1;
        public double WeightSigma { get; init; } = 0.5;
        public double AddConnectionRate { get; init; } = 0.08;
        public double AddNodeRate { get; init; } = 0.03;
        public double DisableInheritRate { get; init; } = 0.75; // if either parent disabled, chance inherit disabled
    }
}


