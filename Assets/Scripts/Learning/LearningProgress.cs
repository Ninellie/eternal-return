using UnityEngine;

namespace EternalReturn.Learning
{
    public class LearningProgress
    {
        public readonly int MaxProgress;
        public readonly int FirstTierPercentage;
        public readonly int SecondTierPercentage;
        public readonly int ThirdTierPercentage;

        private int _progress;
        
        public LearningProgress(int maxProgress, int firstTierPercentage, int secondTierPercentage, int thirdTierPercentage, int progress)
        {
            MaxProgress = maxProgress;
            FirstTierPercentage = firstTierPercentage;
            SecondTierPercentage = secondTierPercentage;
            ThirdTierPercentage = thirdTierPercentage;
            _progress = progress;
        }

        public int GetAmount()
        {
            return _progress;
        }
        
        public void Increase(int value)
        {
            _progress += Mathf.Abs(value);
        }

        public int GetTier()
        {
            if (_progress >= ThirdTierPercentage)
            {
                return 3;
            }

            if (_progress >= SecondTierPercentage)
            {
                return 2;
            }

            if (_progress >= FirstTierPercentage)
            {
                return 1;
            }

            return 0;
        }
    }
}