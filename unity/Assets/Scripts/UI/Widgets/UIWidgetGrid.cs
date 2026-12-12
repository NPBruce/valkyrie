using UnityEngine;

namespace Assets.Scripts.UI.Widgets
{
    public readonly struct UIWidgetCell
    {
        public float X { get; }
        public float Y { get; }
        public float W { get; }
        public float H { get; }

        public UIWidgetCell(float x, float y, float w, float h)
        {
            X = x;
            Y = y;
            W = w;
            H = h;
        }
    }

    /// <summary>
    /// Grid layout manager for UIWidgets panels.
    /// Computes uniform column widths, gutters, row cursors, and exact vertical centering
    /// inside the panel's safe inner frame.
    /// </summary>
    public sealed class UIWidgetGrid
    {
        public float InnerX { get; }
        public float InnerY { get; }
        public float InnerWidth { get; }
        public float InnerHeight { get; }
        public int Columns { get; }
        public float ColumnGap { get; }
        public float RowGap { get; }
        public float ColumnWidth { get; }

        private readonly float[] columnY;

        public UIWidgetGrid(
            float panelX,
            float panelY,
            float panelW,
            float panelH,
            int columns = 2,
            float padX = 2.6f,
            float frameTop = 1.65f,
            float frameBottom = 1.55f,
            float columnGap = 2.0f,
            float rowGap = 0.65f)
        {
            Columns = Mathf.Max(1, columns);
            ColumnGap = columnGap;
            RowGap = rowGap;
            InnerX = panelX + padX;
            InnerY = panelY + frameTop;
            InnerWidth = panelW - padX * 2f;
            InnerHeight = panelH - frameTop - frameBottom;
            ColumnWidth = (InnerWidth - ColumnGap * (Columns - 1)) / Columns;
            columnY = new float[Columns];
            ResetRows(InnerY);
        }

        public float ColumnX(int col)
        {
            int c = Mathf.Clamp(col, 0, Columns - 1);
            return InnerX + c * (ColumnWidth + ColumnGap);
        }

        public float SpanWidth(int colSpan)
        {
            int span = Mathf.Clamp(colSpan, 1, Columns);
            return span * ColumnWidth + (span - 1) * ColumnGap;
        }

        /// <summary>
        /// Centers a content block (and optional footer) vertically inside the safe inner frame,
        /// resets all column cursors to the centered start Y, and returns the footer Y.
        /// </summary>
        public float CenterContentAndFooter(float contentHeight, float footerHeight, float footerGap)
        {
            float totalBlock = contentHeight + footerGap + footerHeight;
            float slack = Mathf.Max(0f, InnerHeight - totalBlock);
            float startY = InnerY + slack * 0.5f;
            ResetRows(startY);
            return startY + contentHeight + footerGap;
        }

        public void ResetRows(float startY)
        {
            for (int i = 0; i < Columns; i++)
            {
                columnY[i] = startY;
            }
        }

        public float CurrentY(int col)
        {
            return columnY[Mathf.Clamp(col, 0, Columns - 1)];
        }

        public UIWidgetCell NextCell(int col, float height, int colSpan = 1, float? customGap = null)
        {
            int c = Mathf.Clamp(col, 0, Columns - 1);
            float y = columnY[c];
            float w = SpanWidth(colSpan);
            float x = ColumnX(c);
            float advance = height + (customGap ?? RowGap);
            int endCol = Mathf.Min(Columns, c + Mathf.Max(1, colSpan));
            for (int i = c; i < endCol; i++)
            {
                columnY[i] = y + advance;
            }
            return new UIWidgetCell(x, y, w, height);
        }
    }
}
