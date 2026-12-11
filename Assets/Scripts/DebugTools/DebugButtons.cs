using System;
using EternalReturn.GameTime;
using EternalReturn.Input;
using EternalReturn.Learning;
using EternalReturn.Resources_Feature;
using EternalReturn.Topics;
using UnityEngine;
using VContainer;

namespace EternalReturn.DebugTools
{
    public class DebugButtons : MonoBehaviour
    {
        [SerializeField] private DebugButtonsDrawer drawer;
        [SerializeField] private int learningProgressValue = 25;
        [SerializeField] private int motivationValue = 25;
        [SerializeField] private int stressValue = 25;
        [SerializeField] private int burnoutValue = 1;
        
        [Inject] private readonly GameTimeController _gameTimeController;
        [Inject] private readonly GameTimeSettings _settings;
        [Inject] private readonly ForumController _forumController;
        [Inject] private readonly LearningController _learningController;
        [Inject] private readonly InputManager _inputManager;
        [Inject] private readonly ResourceProvider _resourceProvider;
        
        private enum FastTimeMode
        {
            ToBadTime,
            ToLateBadTime
        }
        
        private FastTimeMode _mode;
        
        private void Start() => _inputManager.ToggleDebug += ToggleDebug;

        private void OnDestroy() => _inputManager.ToggleDebug -= ToggleDebug;

        private void OnEnable()
        {
            drawer.Buttons.Add(("Ускорить до времени спать", AccelerateToBedTime));
            drawer.Buttons.Add(("Ускорить до завершения дня", AccelerateToLateBedTime));
            drawer.Buttons.Add(("Остановить ускорение", StopAcceleration));
            drawer.Buttons.Add(("Прервать форум", _forumController.Abort));
            drawer.Buttons.Add(("Прервать обучение", _learningController.Abort));
            drawer.Buttons.Add(("Завершить обучение", FinishLearning));
            drawer.Buttons.Add(($"+{learningProgressValue} прогресса обучения", IncreaseLearningProgress));
            drawer.Buttons.Add(($"+{motivationValue} мотивации", IncreaseMotivation));
            drawer.Buttons.Add(($"-{motivationValue} мотивации", DecreaseMotivation));
            drawer.Buttons.Add(($"+{stressValue} стресса", IncreaseStress));
            drawer.Buttons.Add(($"-{stressValue} стресса", DecreaseStress));
            drawer.Buttons.Add(($"+{burnoutValue} выгорания", IncreaseBurnout));
            drawer.Buttons.Add(($"-{burnoutValue} выгорания", DecreaseBurnout));
        }

        private void OnDisable() => drawer.Buttons.Clear();

        private void ToggleDebug() => drawer.ShowDebugButtons = !drawer.ShowDebugButtons;

        private void FinishLearning()
        {
            if (!_learningController.IsLearning) return;
            _learningController.FinishGame();
        }

        private void IncreaseLearningProgress()
        {
            if (!_learningController.IsLearning) return;
            _learningController.Progress.Increase(learningProgressValue);
        }

        private void IncreaseMotivation() => _resourceProvider.Motivation.Increase(motivationValue);
        private void DecreaseMotivation() => _resourceProvider.Motivation.Decrease(motivationValue);
        
        private void IncreaseStress() => _resourceProvider.Stress.Increase(stressValue);
        private void DecreaseStress() => _resourceProvider.Stress.Decrease(stressValue);
        
        private void IncreaseBurnout() => _resourceProvider.Burnout.Increase(burnoutValue);
        private void DecreaseBurnout() => _resourceProvider.Burnout.Decrease(burnoutValue);
        
        private void AccelerateToLateBedTime()
        {
            _gameTimeController.OnLateBedtime += StopAccelerationToLateBedTime;
            _mode = FastTimeMode.ToLateBadTime;
            _settings.IsAccelerationEnabled = true;
        }

        private void AccelerateToBedTime()
        {
            _gameTimeController.OnBedtime += StopAccelerationToBedTime;
            _mode = FastTimeMode.ToBadTime;
            _settings.IsAccelerationEnabled = true;
        }
        
        private void StopAcceleration()
        {
            if (_mode == FastTimeMode.ToBadTime)
            {
                StopAccelerationToBedTime();
                return;
            }

            StopAccelerationToLateBedTime();
        }

        private void StopAccelerationToBedTime()
        {
            _gameTimeController.OnBedtime -= StopAccelerationToBedTime;
            _settings.IsAccelerationEnabled = false;
        }
        
        private void StopAccelerationToLateBedTime()
        {
            _gameTimeController.OnLateBedtime -= StopAccelerationToLateBedTime;
            _settings.IsAccelerationEnabled = false;
        }
    }
}