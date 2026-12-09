using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace EternalReturn.Learning
{
    [CreateAssetMenu(menuName = "Eternal Return/learning-game-config")]
    public class LearningGameConfig : ScriptableObject
    {
        [SerializeField] private int startLearningMotivationCost = 10;
        [SerializeField] private int nodeCompleteMotivationCost = 1;
        [SerializeField] private int motivatedNodeCompleteProgressGain = 2;
        [SerializeField] private int nonMotivatedNodeCompleteProgressGain = 1;
        [SerializeField] private int nodeLostStressGain = 5;
        
        [SerializeField] [Range(0, 1)] private float firstTierPercentage = 0.3f;
        [SerializeField] [Range(0, 1)] private float secondTierPercentage = 0.85f;
        [SerializeField] [Range(0, 1)] private float thirdTierPercentage = 0.99f;
        
        [Tooltip("Пресеты генерации. На каждый процесс обучения выбирается один случайный.")]
        [SerializeField] private LearningPreset[] presets;
        
        public int StartLearningMotivationCost => startLearningMotivationCost;
        public int NodeCompleteMotivationCost => nodeCompleteMotivationCost;
        public int MotivatedNodeCompleteProgressGain => motivatedNodeCompleteProgressGain;
        public int NonMotivatedNodeCompleteProgressGain => nonMotivatedNodeCompleteProgressGain;
        public int NodeLostStressGain => nodeLostStressGain;
        
        public float FirstTierPercentage => firstTierPercentage;
        public float SecondTierPercentage => secondTierPercentage;
        public float ThirdTierPercentage => thirdTierPercentage;


        public LearningPreset RollPreset()
        {
            if (presets == null || presets.Length == 0)
            {
                throw new InvalidOperationException("Forum game config has no presets.");
            }

            return presets[Random.Range(0, presets.Length)];
        }
    }
}
