using EternalReturn.Learning;
using EternalReturn.Resources_Feature;
using EternalReturn.Topics;
using VContainer.Unity;

namespace EternalReturn.Motivation
{
    /// <summary>
    /// Отвечает за изменение мотивации. Единый класс для всех взаимодействий с мотивацией. Не связано с фичей мутаций.
    /// </summary>
    public class MotivationMutationController : IStartable
    {
        private readonly LearningController _learningController;
        private readonly ForumController _forumController;
        private readonly ForumGameConfig _forumGameConfig;
        private readonly LearningGameConfig _learningGameConfig;
        
        private readonly Resource _motivation;
        private readonly Resource _learningProgress;
        
        public MotivationMutationController(ForumController forumController,
            LearningController learningController,
            ResourceProvider resourceProvider,
            ForumGameConfig forumGameConfig,
            LearningGameConfig learningGameConfig)
        {
            _forumController = forumController;
            _learningController = learningController;
            _motivation = resourceProvider.Motivation;
            _forumGameConfig = forumGameConfig;
            _learningGameConfig = learningGameConfig;
        }

        public void Start()
        {
            _learningController.OnLearningStarted += PayStartLearningMotivation;
            _learningController.OnNodeComplete += PayNodeMotivation;
            _forumController.OnMessageComplete += GainMessageMotivation;
        }

        private void PayStartLearningMotivation()
        {
            _motivation.Decrease(_learningGameConfig.StartLearningMotivationCost);
        }

        private void PayNodeMotivation()
        {
            if (_motivation.Amount < _learningGameConfig.NodeCompleteMotivationCost)
            { 
                // _learningProgress.Decrease(_learningGameConfig.MotivatedNodeCompleteProgressGain);
            }
            _motivation.Decrease(_learningGameConfig.NodeCompleteMotivationCost);
        }
        
        private void GainMessageMotivation()
        {
            _motivation.Increase(_forumGameConfig.ForumMotivationGain);
        }
    }
}