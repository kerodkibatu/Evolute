using System;
using System.Collections.Generic;
using System.Linq;

namespace Evolute.NeuralNetwork
{
    public class Network
    {
        private readonly List<Node> _nodes;
        private readonly List<Connection> _connections;
        private readonly List<int> _inputNodeIds;
        private readonly List<int> _outputNodeIds;

        public Network(int inputCount, int outputCount)
        {
            _nodes = new List<Node>();
            _connections = new List<Connection>();
            _inputNodeIds = new List<int>(inputCount);
            _outputNodeIds = new List<int>(outputCount);

            for (int i = 0; i < inputCount; i++)
            {
                var node = new Node(i, NodeType.Input, ActivationFunctions.Sigmoid);
                _nodes.Add(node);
                _inputNodeIds.Add(node.Id);
            }

            for (int i = 0; i < outputCount; i++)
            {
                var id = inputCount + i;
                var node = new Node(id, NodeType.Output, ActivationFunctions.Sigmoid);
                _nodes.Add(node);
                _outputNodeIds.Add(node.Id);
            }
        }

        public IReadOnlyList<Node> Nodes => _nodes;
        public IReadOnlyList<Connection> Connections => _connections;
        public IReadOnlyList<int> InputNodeIds => _inputNodeIds;
        public IReadOnlyList<int> OutputNodeIds => _outputNodeIds;

        public void AddNode(Node node)
        {
            if (_nodes.Any(n => n.Id == node.Id)) return;
            _nodes.Add(node);
        }

        public void AddConnection(Connection connection)
        {
            if (_connections.Any(c => c.FromNodeId == connection.FromNodeId && c.ToNodeId == connection.ToNodeId)) return;
            _connections.Add(connection);
        }

        public double[] Evaluate(double[] inputs)
        {
            if (inputs.Length != _inputNodeIds.Count)
                throw new ArgumentException("Input count mismatch");

            var idToNode = _nodes.ToDictionary(n => n.Id);

            foreach (var node in _nodes)
            {
                node.Value = 0.0;
            }

            for (int i = 0; i < inputs.Length; i++)
            {
                idToNode[_inputNodeIds[i]].Value = inputs[i];
            }

            var enabledConnections = _connections.Where(c => c.Enabled).ToList();
            var incomingByTarget = enabledConnections
                .GroupBy(c => c.ToNodeId)
                .ToDictionary(g => g.Key, g => g.ToList());

            int iterations = _nodes.Count; // sufficient for DAG depth; also handles simple recurrent cases
            for (int step = 0; step < iterations; step++)
            {
                foreach (var node in _nodes)
                {
                    if (node.Type == NodeType.Input)
                        continue;

                    double sum = 0.0;
                    if (incomingByTarget.TryGetValue(node.Id, out var incoming))
                    {
                        for (int i = 0; i < incoming.Count; i++)
                        {
                            var conn = incoming[i];
                            sum += idToNode[conn.FromNodeId].Value * conn.Weight;
                        }
                    }
                    node.Value = node.ActivationFunction(sum);
                }
            }

            return _outputNodeIds.Select(id => idToNode[id].Value).ToArray();
        }
    }

    public class Node
    {
        public int Id { get; }
        public NodeType Type { get; }
        public Func<double, double> ActivationFunction { get; }
        public double Value { get; set; }

        public Node(int id, NodeType type, Func<double, double> activation)
        {
            Id = id;
            Type = type;
            ActivationFunction = activation;
        }
    }

    public class Connection
    {
        public int FromNodeId { get; }
        public int ToNodeId { get; }
        public double Weight { get; set; }
        public bool Enabled { get; set; }

        public Connection(int fromNodeId, int toNodeId, double weight, bool enabled = true)
        {
            FromNodeId = fromNodeId;
            ToNodeId = toNodeId;
            Weight = weight;
            Enabled = enabled;
        }
    }

    public enum NodeType
    {
        Input,
        Hidden,
        Output
    }
}


