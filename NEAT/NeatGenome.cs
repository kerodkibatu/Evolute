using System;
using System.Linq;
using Evolute.Core;
using Evolute.NeuralNetwork;
using Evolute.Simulation;
using Evolute.Utilities;
using Evolute.NEAT.Genes;

namespace Evolute.NEAT
{
    public class NeatGenome : IGenome
    {
        public Network Network { get; }
        public double Fitness { get; set; }
        private readonly InnovationTracker _innovationTracker;
        private readonly NeatParameters _parameters;
        private readonly List<NodeGene> _nodeGenes = new();
        private readonly List<ConnectionGene> _connectionGenes = new();

        public NeatGenome(int inputCount, int outputCount, InnovationTracker innovationTracker, NeatParameters? parameters = null)
        {
            Network = new Network(inputCount, outputCount);
            _innovationTracker = innovationTracker;
            _parameters = parameters ?? new NeatParameters();
            // Ensure tracker won't collide with existing node ids
            var maxExistingNodeId = Network.OutputNodeIds.Max();
            _innovationTracker.EnsureAtLeastNodeId(maxExistingNodeId);
            // Start fully connected from inputs to outputs with small random weights
            foreach (var inputId in Network.InputNodeIds)
            {
                foreach (var outputId in Network.OutputNodeIds)
                {
                    var weight = Random.Shared.NextGaussian() * 0.5;
                    _ = innovationTracker.GetConnectionInnovation(inputId, outputId);
                    Network.AddConnection(new Connection(inputId, outputId, weight));
                    _connectionGenes.Add(new ConnectionGene(innovationTracker.GetConnectionInnovation(inputId, outputId), inputId, outputId, weight));
                }
            }
            foreach (var id in Network.InputNodeIds)
            {
                _nodeGenes.Add(new NodeGene(id, NodeType.Input, ActivationFunctions.Sigmoid));
            }
            foreach (var id in Network.OutputNodeIds)
            {
                _nodeGenes.Add(new NodeGene(id, NodeType.Output, ActivationFunctions.Sigmoid));
            }
        }

        public object Clone()
        {
            var clone = new NeatGenome(Network.InputNodeIds.Count, Network.OutputNodeIds.Count, _innovationTracker);
            foreach (var node in Network.Nodes)
            {
                clone.Network.AddNode(new (node.Id, node.Type, node.ActivationFunction));
            }
            foreach (var conn in Network.Connections)
            {
                clone.Network.AddConnection(new (conn.FromNodeId, conn.ToNodeId, conn.Weight, conn.Enabled));
            }
            clone.Fitness = Fitness;
            foreach (var ng in _nodeGenes)
            {
                clone._nodeGenes.Add(new (ng.Id, ng.Type, ng.Activation));
            }
            foreach (var cg in _connectionGenes)
            {
                clone._connectionGenes.Add(new (cg.InnovationId, cg.FromNodeId, cg.ToNodeId, cg.Weight, cg.Enabled));
            }
            return clone;
        }

        public void Mutate(Random random)
        {
            // Weight mutation: perturb majority, sometimes replace
            foreach (var conn in Network.Connections)
            {
                if (random.NextDouble() < _parameters.WeightPerturbRate)
                {
                    conn.Weight += random.NextGaussian() * _parameters.WeightSigma;
                }
                else if (random.NextDouble() < _parameters.WeightReplaceRate)
                {
                    conn.Weight = random.NextGaussian();
                }
            }
            foreach (var cg in _connectionGenes)
            {
                if (random.NextDouble() < _parameters.WeightPerturbRate)
                {
                    cg.Weight += random.NextGaussian() * _parameters.WeightSigma;
                }
                else if (random.NextDouble() < _parameters.WeightReplaceRate)
                {
                    cg.Weight = random.NextGaussian();
                }
            }

            if (random.NextDouble() < _parameters.AddConnectionRate)
            {
                var fromNodes = Network.Nodes.Where(n => n.Type != NodeType.Output).ToList();
                var toNodes = Network.Nodes.Where(n => n.Type != NodeType.Input).ToList();
                if (fromNodes.Count != 0 && toNodes.Count != 0)
                {
                    var from = fromNodes[random.Next(fromNodes.Count)];
                    var to = toNodes[random.Next(toNodes.Count)];
                    var existing = Network.Connections.Any(c => c.FromNodeId == from.Id && c.ToNodeId == to.Id);
                    if (!existing && from.Id != to.Id)
                    {
                        var innov = _innovationTracker.GetConnectionInnovation(from.Id, to.Id);
                        var w = random.NextGaussian();
                        Network.AddConnection(new (from.Id, to.Id, w));
                        _connectionGenes.Add(new (innov, from.Id, to.Id, w));
                    }
                }
            }

            if (random.NextDouble() < _parameters.AddNodeRate)
            {
                var conn = Network.Connections.FirstOrDefault(c => c.Enabled && random.NextDouble() < 0.5);
                if (conn != null)
                {
                    conn.Enabled = false;
                    var newNodeId = _innovationTracker.GetNodeInnovation();
                    var newNode = new Node(newNodeId, NodeType.Hidden, ActivationFunctions.Sigmoid);
                    Network.AddNode(newNode);
                    Network.AddConnection(new (conn.FromNodeId, newNodeId, 1.0));
                    Network.AddConnection(new (newNodeId, conn.ToNodeId, conn.Weight));
                    _nodeGenes.Add(new NodeGene(newNodeId, NodeType.Hidden, ActivationFunctions.Sigmoid));
                    var innov1 = _innovationTracker.GetConnectionInnovation(conn.FromNodeId, newNodeId);
                    var innov2 = _innovationTracker.GetConnectionInnovation(newNodeId, conn.ToNodeId);
                    _connectionGenes.Add(new (innov1, conn.FromNodeId, newNodeId, 1.0));
                    _connectionGenes.Add(new (innov2, newNodeId, conn.ToNodeId, conn.Weight));
                }
            }
        }

        public IGenome Crossover(IGenome other, Random random)
        {
            var otherGenome = (NeatGenome)other;
            var child = new NeatGenome(Network.InputNodeIds.Count, Network.OutputNodeIds.Count, _innovationTracker, _parameters);

            // Add all nodes from both parents to avoid orphaned connections
            var nodeUnion = Network.Nodes.Concat(otherGenome.Network.Nodes)
                .GroupBy(n => n.Id)
                .Select(g => g.First());
            foreach (var node in nodeUnion)
            {
                child.Network.AddNode(new Node(node.Id, node.Type, node.ActivationFunction));
            }

            var thisConnections = Network.Connections.ToDictionary(c => (c.FromNodeId, c.ToNodeId));
            var otherConnections = otherGenome.Network.Connections.ToDictionary(c => (c.FromNodeId, c.ToNodeId));
            foreach (var key in thisConnections.Keys.Union(otherConnections.Keys))
            {
                var hasA = thisConnections.TryGetValue(key, out var connA);
                var hasB = otherConnections.TryGetValue(key, out var connB);

                if (hasA && hasB)
                {
                var chosen = random.NextDouble() < 0.5 ? connA : connB;
                bool enabled = chosen!.Enabled;
                if ((!connA!.Enabled || !connB!.Enabled) && random.NextDouble() < _parameters.DisableInheritRate)
                {
                    enabled = false;
                }
                child.Network.AddConnection(new Connection(chosen.FromNodeId, chosen.ToNodeId, chosen.Weight, enabled));
                }
                else if (hasA && Fitness >= otherGenome.Fitness && connA != null)
                {
                    child.Network.AddConnection(new Connection(connA.FromNodeId, connA.ToNodeId, connA.Weight, connA.Enabled));
                }
                else if (hasB && otherGenome.Fitness > Fitness && connB != null)
                {
                    child.Network.AddConnection(new Connection(connB.FromNodeId, connB.ToNodeId, connB.Weight, connB.Enabled));
                }
            }

            // Build gene lists for child based on resulting network
            child._nodeGenes.Clear();
            foreach (var n in child.Network.Nodes)
            {
                child._nodeGenes.Add(new NodeGene(n.Id, n.Type, n.ActivationFunction));
            }
            child._connectionGenes.Clear();
            foreach (var c in child.Network.Connections)
            {
                var innov = _innovationTracker.GetConnectionInnovation(c.FromNodeId, c.ToNodeId);
                child._connectionGenes.Add(new ConnectionGene(innov, c.FromNodeId, c.ToNodeId, c.Weight, c.Enabled));
            }
            return child;
        }

        public void EvaluateFitness(IFitnessFunction fitnessFunction)
        {
            Fitness = fitnessFunction.Evaluate(this);
        }

        public IReadOnlyList<ConnectionGene> GetConnectionGenes() => _connectionGenes;
    }
}


