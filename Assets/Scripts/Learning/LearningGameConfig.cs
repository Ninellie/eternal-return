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
        [SerializeField] private int motivatedNodeCompleteProgressGain = 1;
        [SerializeField] private int nodeLostStressGain = 5;
        
        [SerializeField] [Range(0, 100)] private int firstTierPercentage = 30;
        [SerializeField] [Range(0, 100)] private int secondTierPercentage = 85;
        [SerializeField] [Range(0, 100)] private int thirdTierPercentage = 99;
        
        [Tooltip("Пресеты генерации. На каждый процесс обучения выбирается один случайный.")]
        [SerializeField] private LearningPreset[] presets;
        
        public int StartLearningMotivationCost => startLearningMotivationCost;
        public int NodeCompleteMotivationCost => nodeCompleteMotivationCost;
        public int MotivatedNodeCompleteProgressGain => motivatedNodeCompleteProgressGain;
        public int NodeLostStressGain => nodeLostStressGain;
        
        public int FirstTierPercentage => firstTierPercentage;
        public int SecondTierPercentage => secondTierPercentage;
        public int ThirdTierPercentage => thirdTierPercentage;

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
