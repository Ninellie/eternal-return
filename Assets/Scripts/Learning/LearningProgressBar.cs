using EternalReturn.Topics;
using UnityEngine;
using VContainer;

namespace EternalReturn.Learning
{
    public class LearningProgressBar : MonoBehaviour
    {
        [SerializeField]
        private RectTransform bar;
        
        [SerializeField]
        private RectTransform[] tierMarks;
        
        [SerializeField]
        private GameObject background;
        
        [Inject]
        private LearningController _learningController;
        
        private void Start()
        {
            _learningController.OnLearningStarted += SetupIndicator;
            _learningController.OnLearningStarted += UpdateIndicator;
            _learningController.OnLearningFinished += UpdateIndicator;
            
            UpdateIndicator();
        }

        private void UpdateIndicator()
        {
            var isLearning = _learningController.IsLearning;
            
            bar.gameObject.SetActive(isLearning);
            background.SetActive(isLearning);
            
            foreach (var rectTransform in tierMarks)
            {
                rectTransform.gameObject.SetActive(isLearning);
            }
        }

        private void SetupIndicator()
        {
            for (var i = 0; i < tierMarks.Length; i++)
            {
                var value = _learningController.Progress.Tiers[i];

                var mark = tierMarks[i];
                
                mark.anchorMin = new Vector2(value, mark.anchorMin.y);
                mark.anchorMax = new Vector2(value, mark.anchorMax.y);
                mark.anchoredPosition = new Vector2(0, mark.anchoredPosition.y);
            }
        }

        private void Update()
        {
            if (!_learningController.IsLearning) return;
            
            var progress = _learningController.Progress;
            var maxValue = progress.MaxValue;
            var value = progress.GetValue();
            
            ViewHelper.UpdateBar(maxValue, value, bar, ViewHelper.DurationBarMode.RightToLeft);
        }
    }
}