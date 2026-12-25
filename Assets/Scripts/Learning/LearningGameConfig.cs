using System;
using EternalReturn.Stats;
using UnityEngine;
using Random = UnityEngine.Random;

namespace EternalReturn.Learning
{
    [CreateAssetMenu(menuName = "Eternal Return/learning-game-config")]
    public class LearningGameConfig : ScriptableObject
    {
        [SerializeField] private StatConfig progressIncreasePerMotivatedTarget;
        [SerializeField] private StatConfig stressPerLostTarget;
        [SerializeField] private StatConfig targetDurationMultiplier;
        [SerializeField] private StatConfig targetsCountMultiplier;
        
        [SerializeField] private int startLearningMotivationCost = 10;
        [SerializeField] private int nodeCompleteMotivationCost = 1;
        
        [SerializeField] private int nonMotivatedNodeCompleteProgressGain = 1;
        
        [SerializeField] [Range(0, 1)] private float firstTierPercentage = 0.3f;
        [SerializeField] [Range(0, 1)] private float secondTierPercentage = 0.85f;
        [SerializeField] [Range(0, 1)] private float thirdTierPercentage = 0.99f;
        
        [Tooltip("Пресеты генерации. На каждый процесс обучения выбирается один случайный.")]
        [SerializeField] private LearningPreset[] presets;
        
        public int StartLearningMotivationCost => startLearningMotivationCost;
        public int NodeCompleteMotivationCost => nodeCompleteMotivationCost;
        public int NonMotivatedNodeCompleteProgressGain => nonMotivatedNodeCompleteProgressGain;
        
        public float FirstTierPercentage => firstTierPercentage;
        public float SecondTierPercentage => secondTierPercentage;
        public float ThirdTierPercentage => thirdTierPercentage;

        public StatConfig ProgressIncreasePerMotivatedTarget => progressIncreasePerMotivatedTarget;
        public StatConfig StressPerLostTarget => stressPerLostTarget;
        public StatConfig TargetDurationMultiplier => targetDurationMultiplier;
        public StatConfig TargetsCountMultiplier => targetsCountMultiplier;
        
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
