using Evolute.NeuralNetwork;

namespace Evolute.NEAT.Genes
{
    public sealed class NodeGene
    {
        public int Id { get; }
        public NodeType Type { get; }
        public System.Func<double, double> Activation { get; }

        public NodeGene(int id, NodeType type, System.Func<double, double> activation)
        {
            Id = id;
            Type = type;
            Activation = activation;
        }
    }
}


