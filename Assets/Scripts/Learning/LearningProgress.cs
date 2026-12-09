using UnityEngine;

namespace EternalReturn.Learning
{
    public class LearningProgress
    {
        public readonly int MaxValue;
        public readonly float[] Tiers;
        private int _progress;
        
        public LearningProgress(int maxValue, float firstTierPercentage, float secondTierPercentage, float thirdTierPercentage, int progress)
        {
            MaxValue = maxValue;
            Tiers = new float[3] { firstTierPercentage, secondTierPercentage, thirdTierPercentage };
            _progress = progress;
        }

        public int GetValue()
        {
            return _progress;
        }
        
        public void Increase(int value)
        {
            _progress += Mathf.Abs(value);
        }

        public int GetTier()
        {
            var percent = _progress / (float)MaxValue;
            
            if (percent >= Tiers[2])
            {
                return 3;
            }

            if (percent >= Tiers[1])
            {
                return 2;
            }

            if (percent >= Tiers[0])
            {
                return 1;
            }

            return 0;
        }
    }
}