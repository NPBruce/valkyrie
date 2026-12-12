using System;
using UnityEngine;
using Assets.Scripts.Content;

namespace Assets.Scripts.UI
{
    public class UIElementBorder
    {
        protected GameObject[] bLine;

        public static readonly Color DefaultBorderColor = new Color(0.72f, 0.62f, 0.42f, 0.45f);

        public UIElementBorder(UIElement element)
        {
            if (element != null && element.HasThemedFrame()) { bLine = new GameObject[0]; return; }
            CreateBorder(element.GetTransform(), element.GetRectTransform(), element.GetTag(), UITheme.Current.BorderDefault);
        }

        public UIElementBorder(UIElement element, Color color, float thickness = 0.05f)
        {
            if (element != null && element.HasThemedFrame() && color == DefaultBorderColor) { bLine = new GameObject[0]; return; }
            CreateBorder(element.GetTransform(), element.GetRectTransform(), element.GetTag(), color, thickness);
        }

        public UIElementBorder(Transform transform, RectTransform rectTrans, string tag, Color color)
        {
            CreateBorder(transform, rectTrans, tag, color);
        }

        private void CreateBorder(Transform transform, RectTransform rectTrans, string tag, Color color, float thickness = 0.05f)
        {
            if (UIScaler.highContrast)
            {
                if (color == Color.white || color == DefaultBorderColor) color = new Color(1f, 0.92f, 0.23f, 1f);
                thickness = Mathf.Max(thickness, 0.07f);
            }
            else
            {
                UIThemePalette theme = UITheme.Current;
                if (color == Color.red) color = theme.DestructiveInk;
                else if (color == Color.green) color = theme.PositiveInk;
            }

            bLine = new GameObject[1];
            bLine[0] = new GameObject("BorderFrame");
            bLine[0].tag = tag;
            var img = bLine[0].AddComponent<UnityEngine.UI.Image>();
            img.sprite = UIThemeSprites.GetRoundedBorderSprite();
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 2.0f;
            img.color = color;
            img.raycastTarget = false;
            bLine[0].transform.SetParent(transform, false);

            RectTransform rt = bLine[0].GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            float inset = Mathf.Max(1f, thickness * UIScaler.GetPixelsPerUnit() * 0.5f);
            rt.offsetMin = new Vector2(-inset, -inset);
            rt.offsetMax = new Vector2(inset, inset);

            var graphic = transform.GetComponent<UnityEngine.UI.Graphic>();
            if (graphic != null && transform.GetComponent<UnityEngine.UI.Shadow>() == null)
            {
                var shadow = transform.gameObject.AddComponent<UnityEngine.UI.Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
                shadow.effectDistance = new Vector2(0f, -2f);
            }
        }

        /// <summary>
        /// Set border color.</summary>
        /// <param name="color">Color to use.</param>
        public void SetColor(Color color)
        {
            foreach (GameObject line in bLine)
            {
                if (line != null)
                {
                    line.GetComponent<UnityEngine.UI.Image>().color = color;
                }
            }
        }
    }
}
