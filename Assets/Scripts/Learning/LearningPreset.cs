using UnityEngine;

namespace EternalReturn.Learning
{
    [CreateAssetMenu(menuName = "Eternal Return/Learning Preset")]
    public class LearningPreset : ScriptableObject
    {
        [Min(0.1f)]
        [Tooltip("Длительность всего процесса обучения в секундах.")]
        [SerializeField] private float processDuration = 90f;
        
        [Min(1)]
        [Tooltip("Количество узлов, которые появятся за время процесса.")]
        [SerializeField] private int nodesAmount = 100;
 
        [Min(0.1f)]
        [Tooltip("Время жизни одного узла в секундах.")]
        [SerializeField] private float nodeDuration = 3f;

        [Min(1f)]
        [Tooltip("Радиус узла в пикселях.")]
        [SerializeField] private float nodeRadius = 40f;

        public float ProcessDuration => processDuration;

        public int NodesAmount => nodesAmount;

        public float NodeDuration => nodeDuration;

        public float NodeRadius => nodeRadius;
    }
}
