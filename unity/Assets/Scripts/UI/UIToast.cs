using UnityEngine;

namespace Assets.Scripts.UI
{
    /// <summary>Non-blocking fading toast banner for instant UX feedback (e.g. Ctrl+S save confirmation).</summary>
    public static class UIToast
    {
        public static void Show(string message, float durationSeconds = 1.8f)
        {
            Game game = Game.Get();
            if (game == null || game.uICanvas == null || string.IsNullOrEmpty(message)) return;

            UIElement toast = new UIElement(Game.QUESTUI);
            float width = Mathf.Clamp(toast.GetStringWidth(message, UIScaler.GetSmallFont()) + 3f, 10f, 24f);
            toast.SetLocation(UIScaler.GetHCenter(-width * 0.5f), 1.8f, width, 1.8f);
            toast.SetBGColor(new Color(0.05f, 0.14f, 0.10f, 0.95f));
            toast.SetText(message, new Color(0.72f, 0.96f, 0.78f));
            toast.SetFontSize(UIScaler.GetSmallFont());
            new UIElementBorder(toast, new Color(0.35f, 0.85f, 0.6f, 0.85f));

            var timer = toast.GetTransform().gameObject.AddComponent<ToastAutoDestroy>();
            timer.remaining = durationSeconds;
        }

        private class ToastAutoDestroy : MonoBehaviour
        {
            public float remaining = 1.8f;

            private void Update()
            {
                remaining -= Time.deltaTime;
                if (remaining <= 0f)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
