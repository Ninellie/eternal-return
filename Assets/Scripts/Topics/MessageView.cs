using TMPro;
using UnityEngine;

namespace EternalReturn.Topics
{
    public class MessageView : MonoBehaviour
    {
        [SerializeField] private KeyView keyViewPrefab;
        [SerializeField] private RectTransform keysRoot;
        [SerializeField] private RectTransform durationBar;
        [SerializeField] private TextMeshProUGUI timerText;

        private TopicMessage _message;
        private KeyView[] _keys;
        private bool _isInitialized;

        public void Init(TopicMessage message)
        {
            if (_isInitialized) return;
            _message = message;
            CreateKeys();
            message.OnNextKeyPressed += PressNextKey;
            message.OnKeysReset += ResetKeys;
            _isInitialized = true;
        }

        public void UpdateDuration()
        {
            var text = $"{_message.Duration:0.00}";
            timerText.text = text.Trim();
            ViewHelper.UpdateBar(_message.BaseDuration, _message.Duration, durationBar, ViewHelper.DurationBarMode.RightToLeft);
        }

        private void CreateKeys()
        {
            var keys = _message.Keys;
            _keys = new KeyView[keys.Length];
            
            for (var i = 0; i < keys.Length; i++)
            {
                var keyView = Instantiate(keyViewPrefab, keysRoot);
                keyView.Init(keys[i]);
                keyView.Unpress();
                _keys[i] = keyView;
            }
        }

        private void PressNextKey(int id)
        {
            _keys[id].Press();
        }

        private void ResetKeys()
        {
            foreach (var keyView in _keys)
            {
                keyView.Unpress();
            }
        }
    }
}