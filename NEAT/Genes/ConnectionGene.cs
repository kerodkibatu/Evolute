namespace Evolute.NEAT.Genes
{
    public sealed class ConnectionGene
    {
        public int InnovationId { get; }
        public int FromNodeId { get; }
        public int ToNodeId { get; }
        public double Weight { get; set; }
        public bool Enabled { get; set; }

        public ConnectionGene(int innovationId, int fromNodeId, int toNodeId, double weight, bool enabled = true)
        {
            InnovationId = innovationId;
            FromNodeId = fromNodeId;
            ToNodeId = toNodeId;
            Weight = weight;
            Enabled = enabled;
        }
    }
}


