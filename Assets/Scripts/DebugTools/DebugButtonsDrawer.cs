using System;
using System.Collections.Generic;
using UnityEngine;

namespace EternalReturn.DebugTools
{
    public class DebugButtonsDrawer : MonoBehaviour
    {
        [SerializeField] private float buttonWidth = 240f;
        [SerializeField] private float buttonHeight = 60f;
        [SerializeField] private float buttonStep = 70f;
        
        public List<(string label, Action onClick)> Buttons { get; } = new();
        public bool ShowDebugButtons { get; set; }
        
        private readonly Vector3[] _corners = new Vector3[4];
        
        private RectTransform _rectTransform;
        private Vector2 _scroll;
        
        private void Awake() => _rectTransform = GetComponent<RectTransform>();

        private void OnGUI()
        {
            if (!ShowDebugButtons) return;
            
            Draw(Buttons.ToArray());
        }
        
        private void Draw(params (string label, Action onClick)[] buttons)
        {
            if (buttons.Length == 0) return;

            var r = DrawTools.GetGuiRect(_rectTransform, _corners);
            var stackH = (buttons.Length - 1) * buttonStep + buttonHeight;

            if (stackH <= r.height)
            {
                var left = r.x + (r.width - buttonWidth) * _rectTransform.pivot.x;
                var top  = r.y + (r.height - stackH) * (1f - _rectTransform.pivot.y);

                DrawButtons(buttons, left, top);
                return;
            }
            
            var scrollbarW = GUI.skin.verticalScrollbar.fixedWidth;
            if (scrollbarW <= 0f) scrollbarW = 15f;

            var viewW = r.width - scrollbarW;
            var viewRect = new Rect(0f, 0f, viewW, stackH);

            _scroll = GUI.BeginScrollView(
                r, _scroll, viewRect,
                false, true,
                GUIStyle.none, GUI.skin.verticalScrollbar);
            
            var localLeft = Mathf.Max(0f, (viewW - buttonWidth) * _rectTransform.pivot.x);
            
            DrawButtons(buttons, localLeft, 0f);

            GUI.EndScrollView();
        }

        private void DrawButtons((string label, Action onClick)[] buttons, float left, float top)
        {
            for (var i = 0; i < buttons.Length; i++)
            {
                var btn = new Rect(left, top + i * buttonStep, buttonWidth, buttonHeight);

                if (GUI.Button(btn, buttons[i].label))
                {
                    buttons[i].onClick?.Invoke();
                }
            }
        }
    }
}