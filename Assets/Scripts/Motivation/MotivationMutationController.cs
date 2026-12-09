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
        
        public MotivationMutationController(ForumController forumController,
            LearningController learningController,
            ResourceProvider resourceProvider,
            ForumGameConfig forumGameConfig,
            LearningGameConfig learningGameConfig)
        {
            _forumController = forumController;
            _learningController = learningController;
            _forumGameConfig = forumGameConfig;
            _learningGameConfig = learningGameConfig;
        }

        public void Start()
        {
            _forumController.OnMessageComplete += GainMessageMotivation;
        }
        
        
        private void GainMessageMotivation()
        {
            // _motivation.Increase(_forumGameConfig.ForumMotivationGain);
        }
    }
}