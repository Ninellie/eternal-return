using EternalReturn.Learning;
using EternalReturn.Resources_Feature;
using EternalReturn.Topics;
using VContainer.Unity;

namespace EternalReturn.Stress
{
    public class StressController : IStartable
    {
        private readonly LearningController _learningController;
        private readonly LearningGameConfig _learningGameConfig;
        private readonly ForumGameConfig _forumGameConfig;
        private readonly ForumController _forumController;
        private readonly Resource _stress;
        
        public StressController(LearningController learningController,
            ForumController forumController,
            ResourceProvider resourceProvider,
            LearningGameConfig learningGameConfig,
            ForumGameConfig forumGameConfig)
        {
            _learningController = learningController;
            _forumController = forumController;
            _learningGameConfig = learningGameConfig;
            _forumGameConfig = forumGameConfig;
            _stress = resourceProvider.Stress;
        }

        public void Start()
        {
            _learningController.OnNodeLost += GainLearningStress;
            _forumController.OnMessageLost += GainForumStress;
        }

        private void GainLearningStress()
        {
            _stress.Increase(_learningGameConfig.NodeLostStressGain);
        }
        
        private void GainForumStress()
        {
            _stress.Increase(_forumGameConfig.LostMessageStressGain);
        }
    }
}