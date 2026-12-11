using UnityEngine;

namespace EternalReturn.DebugTools
{
    public static class DrawTools
    {
        public static Rect GetGuiRect(RectTransform area, Vector3[] corners)
        {
            area.GetWorldCorners(corners);
            
            var bl = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
            var tr = RectTransformUtility.WorldToScreenPoint(null, corners[2]);

            var width  = tr.x - bl.x;
            var height = tr.y - bl.y;
            
            return new Rect(bl.x, Screen.height - tr.y, width, height);
        }
    }
}