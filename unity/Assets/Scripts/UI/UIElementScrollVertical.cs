using UnityEngine;

namespace Assets.Scripts.UI
{
    public class UIElementScrollVertical : UIElement
    {
        protected GameObject scrollBG;
        protected GameObject scrollArea;
        protected GameObject scrollBar;
        protected GameObject scrollBarHandle;

        public UIElementScrollVertical(string t = "") : base(t)
        {
        }

        protected override void CreateBG(Transform parent)
        {
            base.CreateBG(parent);

            scrollBG = new GameObject("scrollBG");
            scrollBG.tag = tag;
            scrollBG.AddComponent<UnityEngine.UI.Image>().color = Color.white;
            scrollBG.transform.SetParent(bg.transform, false);
            var mask = scrollBG.AddComponent<UnityEngine.UI.Mask>();
            mask.showMaskGraphic = false;
            UnityEngine.UI.ScrollRect scrollRect = scrollBG.AddComponent<UnityEngine.UI.ScrollRect>();

            scrollArea = new GameObject("scroll");
            scrollArea.tag = tag;
            scrollArea.AddComponent<RectTransform>();
            scrollArea.transform.SetParent(scrollBG.transform);

            UIThemePalette theme = UITheme.Current;
            scrollBar = new GameObject("scrollbar");
            scrollBar.tag = tag;
            var trackImg = scrollBar.AddComponent<UnityEngine.UI.Image>();
            trackImg.sprite = Assets.Scripts.UI.Widgets.UIWidgetSprites.GetSliderTrack(theme);
            trackImg.type = UnityEngine.UI.Image.Type.Sliced;
            trackImg.color = new Color(1f, 1f, 1f, 0.55f);
            scrollBar.transform.SetParent(bg.transform, false);
            UnityEngine.UI.Scrollbar scrollBarCmp = scrollBar.AddComponent<UnityEngine.UI.Scrollbar>();
            scrollBarCmp.direction = UnityEngine.UI.Scrollbar.Direction.BottomToTop;
            scrollRect.verticalScrollbar = scrollBarCmp;

            scrollBarHandle = new GameObject("scrollbarhandle");
            scrollBarHandle.tag = tag;
            var handleImg = scrollBarHandle.AddComponent<UnityEngine.UI.Image>();
            handleImg.sprite = UIThemeSprites.GetButtonSprite();
            handleImg.type = UnityEngine.UI.Image.Type.Sliced;
            handleImg.pixelsPerUnitMultiplier = 2.0f;
            handleImg.color = new Color(theme.Accent.r, theme.Accent.g, theme.Accent.b, 0.92f);
            scrollBarHandle.transform.SetParent(scrollBar.transform, false);

            scrollBarCmp.handleRect = scrollBarHandle.GetComponent<RectTransform>();
            scrollBarCmp.handleRect.offsetMin = Vector2.zero;
            scrollBarCmp.handleRect.offsetMax = Vector2.zero;

            scrollRect.content = scrollArea.GetComponent<RectTransform>();
            scrollRect.horizontal = false;
            scrollRect.scrollSensitivity = 40f;
        }

        public override void SetLocationPixels(float x, float y, float width, float height)
        {
            base.SetLocationPixels(x, y, width, height);

            float ppu = UIScaler.GetPixelsPerUnit();
            float inset = 0.16f * ppu;
            float barWidth = 0.24f * ppu;
            float barMargin = 0.12f * ppu;
            float viewW = Mathf.Max(4f, width - (barWidth + barMargin * 2f + inset));
            float viewH = Mathf.Max(4f, height - inset * 2f);

            RectTransform scrollBGTrans = scrollBG.GetComponent<RectTransform>();
            scrollBGTrans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, inset, viewH);
            scrollBGTrans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, inset, viewW);

            RectTransform scrollTrans = scrollArea.GetComponent<RectTransform>();
            scrollTrans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0, viewH);
            scrollTrans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0, viewW);

            RectTransform scrollBarTrans = scrollBar.GetComponent<RectTransform>();
            scrollBarTrans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, barMargin, Mathf.Max(4f, height - (barMargin * 2f)));
            scrollBarTrans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Right, barMargin, barWidth);
        }

        public void SetHorizontalScroll(float contentWidthUnits)
        {
            var scrollRect = scrollBG.GetComponent<UnityEngine.UI.ScrollRect>();
            scrollRect.horizontal = true;
            float ppu = UIScaler.GetPixelsPerUnit();
            float targetW = Mathf.Max(scrollBG.GetComponent<RectTransform>().rect.width, contentWidthUnits * ppu);
            scrollArea.GetComponent<RectTransform>().SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0, targetW);
        }

        public Transform GetScrollTransform()
        {
            return scrollArea.transform;
        }

        public virtual void SetScrollSize(float size)
        {
            float height = size * UIScaler.GetPixelsPerUnit();
            if (height < scrollBar.GetComponent<RectTransform>().rect.height)
            {
                height = scrollBar.GetComponent<RectTransform>().rect.height;
            }
            scrollArea.GetComponent<RectTransform>().SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0, height);
        }

        public virtual void SetScrollPosition(float pos)
        {
            scrollArea.GetComponent<RectTransform>().anchoredPosition = new Vector2(scrollArea.GetComponent<RectTransform>().anchoredPosition.x, pos + scrollArea.GetComponent<RectTransform>().rect.y);
        }

        public virtual float GetScrollPosition()
        {
            return scrollArea.GetComponent<RectTransform>().anchoredPosition.y - scrollArea.GetComponent<RectTransform>().rect.y;
        }

        public void AddScrollListener(UnityEngine.Events.UnityAction<Vector2> call)
        {
            scrollBG.GetComponent<UnityEngine.UI.ScrollRect>().onValueChanged.AddListener(call);
        }

        public void RemoveScrollListener(UnityEngine.Events.UnityAction<Vector2> call)
        {
            scrollBG.GetComponent<UnityEngine.UI.ScrollRect>().onValueChanged.RemoveListener(call);
        }
    }
}
