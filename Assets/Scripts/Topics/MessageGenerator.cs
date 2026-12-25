using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace EternalReturn.Topics
{
    public class MessageGenerator
    {
        private readonly ForumGameConfig _config;

        public MessageGenerator(ForumGameConfig config)
        {
            _config = config;
        }

        public float RollDuration()
        {
            return Roll(_config.TopicDuration);
        }

        public Queue<TopicMessage> Generate(float duration, float messageAnswerTime, Vector2Int symbolsAmount)
        {
            var intervals = GenerateIntervals(duration);
            var messages = new Queue<TopicMessage>(intervals.Length);

            foreach (var interval in intervals)
            {
                var symbols = CreateMessageKeys(symbolsAmount);
                
                messages.Enqueue(new TopicMessage(symbols, interval, messageAnswerTime));
            }

            return messages;
        }

        private KeyCode[] CreateMessageKeys(Vector2Int symbolsAmount)
        {
            var allowedKeys = _config.AllowedKeys;

            var amount = Random.Range(symbolsAmount.x, symbolsAmount.y);
            var keys = new KeyCode[amount];

            for (var i = 0; i < amount; i++)
            {
                var randomIndex = Random.Range(0, allowedKeys.Length);
                var randomKeyCode = allowedKeys[randomIndex];
                keys[i] = randomKeyCode;
            }

            return keys;
        }
        
        private float[] GenerateIntervals(float duration)
        {
            var preset = RollPreset();
            var amount = Mathf.Max(1, Mathf.RoundToInt(duration * _config.AverageMessagesPerSecond));

            var builder = new IntervalSequenceBuilder(duration, amount)
                .WithPeak(Roll(preset.PeakPosition), Roll(preset.Sharpness))
                .WithFloor(preset.Floor)
                .WithNoise(preset.NoiseAmplitude)
                .WithNoiseWave(Roll(preset.NoiseLowFrequency), RollPhase())
                .WithNoiseWave(Roll(preset.NoiseHighFrequency), RollPhase())
                .WithOffsets(RollOffsets(amount, preset.OffsetsJitter));

            var burstsAmount = Random.Range(preset.BurstsAmount.x, preset.BurstsAmount.y + 1);
            for (var i = 0; i < burstsAmount; i++)
            {
                builder.WithBurst(Roll(preset.BurstCenter), Roll(preset.BurstWidth), Roll(preset.BurstAmplitude));
            }

            return builder.Build();
        }

        private IntervalsPreset RollPreset()
        {
            var presets = _config.Presets;
            if (presets == null || presets.Length == 0)
            {
                throw new InvalidOperationException("TopicSettings has no intervals presets.");
            }

            return presets[Random.Range(0, presets.Length)];
        }

        private static float Roll(Vector2 range)
        {
            return Random.Range(range.x, range.y);
        }

        private static float RollPhase()
        {
            return Random.Range(0f, Mathf.PI * 2f);
        }

        private static float[] RollOffsets(int amount, float jitter)
        {
            var offsets = new float[amount];
            for (var i = 0; i < amount; i++)
            {
                offsets[i] = 0.5f + (Random.value - 0.5f) * jitter;
            }

            return offsets;
        }
    }
}
