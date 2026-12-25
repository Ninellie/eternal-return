using EternalReturn.Stats;
using UnityEngine;

namespace EternalReturn.Topics
{
    [CreateAssetMenu(menuName = "Eternal Return/forum-game-config")]
    public class ForumGameConfig : ScriptableObject
    {
        [SerializeField]
        public StatConfig StressPerLostMessage;
        
        [SerializeField]
        public StatConfig MotivationPerCompletedMessage;
        
        [Header("Slots")]
        public int SlotsAmount;

        [Header("Topic")]
        [Tooltip("Длительность темы (min, max).")]
        public Vector2 TopicDuration = new(100f, 200f);
        
        public float Cooldown = 20;

        [Header("Messages")]
        [Tooltip("Время, которое живёт сообщение пока не будет сочтено неотвеченным.")]
        public StatConfig MessageAnswerTime;
        
        [Tooltip("Среднее количество сообщений в секунду. Количество сообщений в теме = длительность * это значение.")]
        public float AverageMessagesPerSecond;

        [Tooltip("Минимальное количество символов в сообщении.")]
        public int MinSymbolsAmount = 1;
        
        [Tooltip("Максимальное количество символов в сообщении.")]
        public StatConfig MaxSymbolsAmount;
        
        [Tooltip("Символы, из которых случайно составляются сообщения.")]
        public KeyCode[] AllowedKeys = { KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R, KeyCode.T  };

        [Header("Intervals")]
        [Tooltip("Пресеты интервалов. На каждую тему выбирается один случайный.")]
        public IntervalsPreset[] Presets;

        [Header("Preview")]
        public AnimationCurve PreviewCurve = new();

        [ContextMenu("Generate Preview Curve")]
        public void GeneratePreviewCurve()
        {
            const int Windows = 20;

            var generator = new MessageGenerator(this);
            var duration = generator.RollDuration();
            if (duration <= 0f) return;

            var messages = generator.Generate(duration, MessageAnswerTime.BaseValue, new Vector2Int(MinSymbolsAmount, (int)MaxSymbolsAmount.BaseValue));
            var windowWidth = duration / Windows;
            var counts = new int[Windows];
            var time = 0f;

            foreach (var message in messages)
            {
                time += message.Interval;
                var window = Mathf.Min((int)(time / windowWidth), Windows - 1);
                counts[window]++;
            }

            var curve = new AnimationCurve();
            for (var i = 0; i < Windows; i++)
            {
                curve.AddKey((i + 0.5f) * windowWidth, counts[i] / windowWidth);
            }

            for (var i = 0; i < curve.length; i++)
            {
                curve.SmoothTangents(i, 0f);
            }

            PreviewCurve = curve;

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        private void OnValidate()
        {
            var minDuration = Mathf.Max(Mathf.Min(TopicDuration.x, TopicDuration.y), 0f);
            var maxDuration = Mathf.Max(TopicDuration.x, TopicDuration.y);
            TopicDuration = new Vector2(minDuration, maxDuration);
            AverageMessagesPerSecond = Mathf.Max(AverageMessagesPerSecond, 0f);
        }
    }
}
