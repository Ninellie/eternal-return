using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace EternalReturn.Learning
{
    public class NodeGenerator
    {
        private readonly LearningGameConfig _settings;

        public NodeGenerator(LearningGameConfig settings)
        {
            _settings = settings;
        }

        public LearningProcess Generate(LearningController controller)
        {
            var preset = _settings.RollPreset();
            var nodes = GenerateNodes(preset.ProcessDuration, preset.NodesAmount, preset.NodeDuration);
            return new LearningProcess(preset.ProcessDuration, preset.NodeRadius, nodes, controller);
        }
        
        private static Queue<LearningNode> GenerateNodes(float duration, int nodesAmount, float nodeDuration)
        {
            var nodes = new Queue<LearningNode>();
            if (nodesAmount <= 0) return nodes;

            var interval = duration / nodesAmount;

            for (var i = 0; i < nodesAmount; i++)
            {
                var position = new Vector2(Random.value, Random.value);
                nodes.Enqueue(new LearningNode(position, interval, nodeDuration));
            }

            return nodes;
        }
    }
}
