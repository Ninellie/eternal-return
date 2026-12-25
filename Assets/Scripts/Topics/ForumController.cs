using System;
using System.Linq;
using EternalReturn.GameTime;
using EternalReturn.Input;
using EternalReturn.Resources_Feature;
using EternalReturn.Stats;
using UnityEngine;
using VContainer.Unity;

namespace EternalReturn.Topics
{
    public class ForumController : IStartable, ITickable
    {
        public event Action<TopicSlot> OnTopicOpened;
        public event Action<Topic> OnTopicSelected;
        public event Action<Topic> OnTopicClosed;
        public event Action<Topic> OnTopicAborted;
        public event Action OnMessageLost;
        public event Action OnMessageComplete;
        
        public bool HasUnoccupiedSlot => _slots.Any(x => x.Status == SlotStatus.Unoccupied);
        public int SlotCount => _slots.Length;
        public float Cooldown => _cooldown;

        private readonly InputManager _inputManager;
        private readonly ForumGameConfig _config;
        private readonly MessageGenerator _messageGenerator;
        private readonly TopicSlot[] _slots;
        private readonly DayCycleController _dayCycleController;
        private readonly Resource _stress;
        private readonly Resource _motivation;

        private readonly Stat _motivationPerCompletedMessage;
        private readonly Stat _messageAnswerTime;
        private readonly Stat _stressPerLostMessage;
        private readonly Stat _maxSymbolsAmount;
        
        private Topic _selectedTopic;
        private int _pauseCount;
        private float _cooldown;
        
        public ForumController(
            ForumGameConfig config,
            InputManager inputManager,
            DayCycleController dayCycleController,
            ResourceProvider resourceProvider,
            StatProvider statProvider)
        {
            _inputManager = inputManager;
            _config = config;
            _messageGenerator = new MessageGenerator(config);
            _slots = new TopicSlot[config.SlotsAmount];
            _dayCycleController = dayCycleController;
            _stress = resourceProvider.Stress;
            _motivation = resourceProvider.Motivation;

            _motivationPerCompletedMessage = statProvider.AddStat(_config.MotivationPerCompletedMessage);
            _messageAnswerTime = statProvider.AddStat(_config.MessageAnswerTime);
            _stressPerLostMessage = statProvider.AddStat(_config.StressPerLostMessage);
            _maxSymbolsAmount = statProvider.AddStat(_config.MaxSymbolsAmount);
        }
        
        public void Start()
        {
            for (var i = 0; i < _slots.Length; i++)
            {
                _slots[i] = new TopicSlot
                {
                    Id = i + 1,
                    Status = SlotStatus.Unoccupied,
                };
            }
            
            _inputManager.OnSelectSlot += SelectTopic;
            _inputManager.OnKeyPressed += PressKey;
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
            if (_pauseCount > 0) return;

            _cooldown -= Time.deltaTime;
            
            foreach (var slot in _slots.Where(x => x.Status == SlotStatus.Occupied))
            {
                slot.Topic.Tick(Time.deltaTime);

                // Если тема мёртвая - надо закрыть.
                if (!slot.Topic.IsDead()) continue;

                CloseTopicInSlot(slot);
            }
        }

        private void CloseTopicInSlot(TopicSlot topicSlot)
        {
            var closedTopic = topicSlot.Topic;
            
            topicSlot.Topic = null;
            topicSlot.Status = SlotStatus.Unoccupied;
            
            OnTopicClosed?.Invoke(closedTopic);
            
            var hasOccupiedSlot = _slots.Any(x => x.Status == SlotStatus.Occupied);

            if (!hasOccupiedSlot)
            {
                _selectedTopic = null;
                return;
            }
            
            var first = _slots.First(x => x.Status == SlotStatus.Occupied);
            
            SelectTopic(first.Id);
        }

        public void CreateTopic()
        {
            if (_cooldown > 0)
            {
                return;
            }
            
            var topicSlot = _slots.First(x => x.Status == SlotStatus.Unoccupied);
            
            var duration = _messageGenerator.RollDuration();
            var answerTime = _messageAnswerTime.Value;
            var symbolsRange = new Vector2Int(_config.MinSymbolsAmount, (int)_maxSymbolsAmount.Value);
            
            var messages = _messageGenerator.Generate(duration, answerTime, symbolsRange);

            topicSlot.Topic = new Topic(topicSlot.Id, duration, messages, this);
            topicSlot.Status = SlotStatus.Occupied;
            
            OnTopicOpened?.Invoke(topicSlot);
            
            SelectTopic(topicSlot.Id);
            
            _cooldown = _config.Cooldown;
            
            Debug.Log("Topic Created");
        }

        private void SelectTopic(int id)
        {
            var topicSlot = _slots.First(x => x.Id == id);
            
            if (topicSlot.Status != SlotStatus.Occupied) return;
            
            _selectedTopic = topicSlot.Topic;
            
            Debug.Log($"Topic {id} selected.");
            
            OnTopicSelected?.Invoke(topicSlot.Topic);
        }

        private void PressKey(KeyCode key)
        {
            _selectedTopic?.TryPressKey(key);
        }

        public void Abort()
        {
            foreach (var slot in _slots.Where(x => x.Status == SlotStatus.Occupied).ToList())
            {
                var topic = slot.Topic;
                slot.Topic = null;
                slot.Status = SlotStatus.Unoccupied;
                OnTopicAborted?.Invoke(topic);
            }

            _selectedTopic = null;
        }

        public void MessageLost()
        {
            _stress.Increase((int)_stressPerLostMessage.Value);
            OnMessageLost?.Invoke();
        }
                
        public void MessageComplete()
        {
            _motivation.Increase((int)_motivationPerCompletedMessage.Value);
            OnMessageComplete?.Invoke();
        }
    }
}