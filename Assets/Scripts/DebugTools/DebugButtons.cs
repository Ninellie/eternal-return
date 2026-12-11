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
        }

        private void OnDisable() => drawer.Buttons.Clear();

        private void ToggleDebug() => drawer.ShowDebugButtons = !drawer.ShowDebugButtons;
        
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