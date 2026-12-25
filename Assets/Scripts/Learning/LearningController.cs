using System;
using System.Collections.Generic;
using EternalReturn.GameTime;
using EternalReturn.Resources_Feature;
using EternalReturn.Skills;
using EternalReturn.Stats;
using UnityEngine;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace EternalReturn.Learning
{
    public class LearningController : IStartable, ITickable
    {
        public event Action OnLearningStarted;
        public event Action OnLearningFinished;
        public event Action OnLearningAborted;
        // public event Action<LearningNode> OnNewNode;
        // public event Action OnNodeLost;
        // public event Action OnNodeComplete;
        
        public bool IsLearning { get; private set; }
        public LearningProcess Process { get; private set; }
        public LearningProgress Progress { get; private set; }
        
        private readonly LearningGameConfig _config;
        private readonly SkillsController _skillsController;
        private readonly DayCycleController _dayCycleController;
        private readonly Resource _stress;
        private readonly Resource _motivation;
        
        private Skill _reward;
        private int _pauseCount;
        
        private readonly Stat _progressIncreasePerMotivatedTarget;
        private readonly Stat _stressPerLostTarget;
        private readonly Stat _targetDurationMultiplier;
        private readonly Stat _targetsCountMultiplier;
        
        
        public LearningController(
            LearningGameConfig settings,
            SkillsController skillsController,
            DayCycleController dayCycleController,
            ResourceProvider resourceProvider,
            StatProvider statProvider)
        {
            _config = settings;
            _skillsController = skillsController;
            _dayCycleController = dayCycleController;
            _stress = resourceProvider.Stress;
            _motivation = resourceProvider.Motivation;
            
            _progressIncreasePerMotivatedTarget = statProvider.AddStat(_config.ProgressIncreasePerMotivatedTarget);
            _stressPerLostTarget = statProvider.AddStat(_config.StressPerLostTarget);
            _targetDurationMultiplier = statProvider.AddStat(_config.TargetDurationMultiplier);
            _targetsCountMultiplier = statProvider.AddStat(_config.TargetsCountMultiplier);
        }

        public void Start()
        {
            _dayCycleController.OnDayEnded += Abort;
        }

        public void Pause()
        {
            _pauseCount++;
        }

        public void Resume()
        {
            _pauseCount = Mathf.Max(_pauseCount - 1, 0);
        }

        public void Tick()
        {
            if (!IsLearning) return;
            if (_pauseCount > 0) return;

            Process.Tick(Time.deltaTime);

            if (Process.Duration > 0) return;

            FinishGame();
        }

        public void FinishGame()
        {
            var tier = Progress.GetTier();
            
            if (tier > 0)
            {
                _reward.Tier = tier;
                _skillsController.TryPlaceInNearestSocket(_reward);
            }
            
            IsLearning = false;
            Process = null;
            Progress = null;
            _reward = null;
            
            OnLearningFinished?.Invoke();
        }
        
        public void StartLearning(Skill skill)
        {
            var cost = _config.StartLearningMotivationCost;
            
            if (_motivation.Amount < cost)
            {
                return;
            }
            
            _motivation.Decrease(cost);
            
            _reward = skill;
            
            var preset = _config.RollPreset();
            
            var targetCount = (int)(preset.NodesAmount * _targetsCountMultiplier.Value);
            var targetDuration = (int)(preset.NodeDuration * _targetDurationMultiplier.Value);
            
            var nodes = GenerateNodes(preset.ProcessDuration, targetCount, targetDuration);
            
            var firstTierPercentage = _config.FirstTierPercentage;
            var secondTierPercentage = _config.SecondTierPercentage;
            var thirdTierPercentage = _config.ThirdTierPercentage;
            
            Process = new LearningProcess(
                preset.ProcessDuration, preset.NodeRadius, nodes, this);
            
            Progress = new LearningProgress(
                nodes.Count, firstTierPercentage, secondTierPercentage, thirdTierPercentage, 0);
            
            IsLearning = true;
            OnLearningStarted?.Invoke();
        }

        public void Abort()
        {
            if (!IsLearning) return;

            _reward = null;
            Process = null;
            Progress = null;
            IsLearning = false;
            
            OnLearningFinished?.Invoke();
            OnLearningAborted?.Invoke();
        }

        public void NodeLost()
        {
            // OnNodeLost?.Invoke();
            var stressGain = (int)_stressPerLostTarget.Value;
            _stress.Increase(stressGain);
        }

        public void NodeComplete()
        {
            var cost = _config.NodeCompleteMotivationCost;
            
            Progress.Increase(_motivation.Amount >= cost
                ? (int) _progressIncreasePerMotivatedTarget.Value
                : _config.NonMotivatedNodeCompleteProgressGain);

            _motivation.Decrease(cost);
            
            // OnNodeComplete?.Invoke();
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
