using System.Collections.Generic;

namespace Evolute.NEAT
{
    public class InnovationTracker
    {
        private int _nextNodeId;
        private readonly Dictionary<(int from, int to), int> _connectionInnovations;

        public InnovationTracker(int startingNodeId = 0)
        {
            _nextNodeId = startingNodeId;
            _connectionInnovations = new Dictionary<(int from, int to), int>();
        }

        public int GetNodeInnovation()
        {
            return ++_nextNodeId;
        }

        public void EnsureAtLeastNodeId(int nodeId)
        {
            if (nodeId > _nextNodeId)
            {
                _nextNodeId = nodeId;
            }
        }

        public int GetConnectionInnovation(int fromNodeId, int toNodeId)
        {
            var key = (fromNodeId, toNodeId);
            if (_connectionInnovations.TryGetValue(key, out var id))
            {
                return id;
            }

            var newId = _connectionInnovations.Count + 1;
            _connectionInnovations[key] = newId;
            return newId;
        }
    }
}


