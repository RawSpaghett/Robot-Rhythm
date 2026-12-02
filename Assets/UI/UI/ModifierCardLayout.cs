using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Center short lists and incomplete rows; keep larger lists readable in the scroll view.
public class ModifierCardLayout : LayoutGroup
{
    [Min(200)] public float minimumCardWidth = 360;
    [Min(200)] public float singleCardWidth = 640;
    [Min(100)] public float cardHeight = 170;
    [Min(0)] public float spacing = 20;
    public Text browseHint;

    private int columns = 1;
    private readonly List<float> rowHeights = new List<float>();
    private float rowsHeight;
    private float ViewportHeight => ((RectTransform)transform.parent).rect.height;

    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();
        float availableWidth = Mathf.Max(0, rectTransform.rect.width - padding.horizontal);
        int fittingColumns = Mathf.Max(1, Mathf.FloorToInt((availableWidth + spacing) / (minimumCardWidth + spacing)));
        int desiredColumns = rectChildren.Count >= 5 || rectChildren.Count == 3 ? 3 : rectChildren.Count > 1 ? 2 : 1;
        columns = Mathf.Min(fittingColumns, desiredColumns);
        SetLayoutInputForAxis(0, 0, 1, 0);
    }

    public override void SetLayoutHorizontal()
    {
        float width = (rectTransform.rect.width - padding.horizontal - spacing * (columns - 1)) / columns;
        if (columns == 1) width = Mathf.Min(width, singleCardWidth);
        for (int i = 0; i < rectChildren.Count; i++)
        {
            int rowCount = Mathf.Min(columns, rectChildren.Count - (i / columns) * columns);
            float left = (rectTransform.rect.width - rowCount * width - (rowCount - 1) * spacing) * .5f;
            SetChildAlongAxis(rectChildren[i], 0, left + (i % columns) * (width + spacing), width);
            var card = rectChildren[i].GetComponent<ModifierCardView>();
            if (card != null) { card.Arrange(width); continue; }
            var label = rectChildren[i].GetComponentInChildren<Text>();
            if (label != null)
            {
                // The paper's torn edges scale with its width, so its text inset must too.
                float inset = Mathf.Max(55, width * .16f);
                label.rectTransform.offsetMin = new Vector2(inset, 20);
                label.rectTransform.offsetMax = new Vector2(-inset, -20);
            }
        }
    }

    public override void CalculateLayoutInputVertical()
    {
        rowHeights.Clear();
        rowsHeight = 0;
        float minimumHeight = rectChildren.Count == 1 ? 220 : rectChildren.Count == 2 ? 190 : cardHeight;
        for (int i = 0; i < rectChildren.Count; i += columns)
        {
            float height = minimumHeight;
            for (int j = i; j < Mathf.Min(i + columns, rectChildren.Count); j++)
            {
                var card = rectChildren[j].GetComponent<ModifierCardView>();
                if (card != null) height = Mathf.Max(height, card.Arrange(rectChildren[j].rect.width));
                else
                {
                    var label = rectChildren[j].GetComponentInChildren<Text>();
                    if (label != null) height = Mathf.Max(height, label.preferredHeight + 56);
                }
            }
            rowHeights.Add(height);
            rowsHeight += height;
        }
        rowsHeight += Mathf.Max(0, rowHeights.Count - 1) * spacing + padding.vertical;
        SetLayoutInputForAxis(Mathf.Max(ViewportHeight, rowsHeight), Mathf.Max(ViewportHeight, rowsHeight), 0, 1);
        if (browseHint != null)
            browseHint.text = rectChildren.Count == 0 ? "NO MODIFIERS AVAILABLE" : rowsHeight > ViewportHeight + 1
                ? string.Empty : rectChildren.Count + (rectChildren.Count == 1 ? " MODIFIER AVAILABLE" : " MODIFIERS AVAILABLE");
    }

    private RectMask2D edgeMask;
    private ScrollRect scroll;
    private Canvas ownerCanvas;

    private void LateUpdate()
    {
        if (!edgeMask) edgeMask = transform.parent.GetComponent<RectMask2D>();
        if (!scroll) scroll = transform.parent.GetComponent<ScrollRect>();
        if (!ownerCanvas) ownerCanvas = GetComponentInParent<Canvas>();
        if (!edgeMask || !scroll || !ownerCanvas) return;

        float overflow = Mathf.Max(0, rectTransform.rect.height - ViewportHeight);
        float position = Mathf.Clamp01(scroll.verticalNormalizedPosition);
        const float fade = 34f;
        float above = Mathf.Min(fade, overflow * (1 - position));
        float below = Mathf.Min(fade, overflow * position);
        // Ease out each soft edge as the last pixels on that side come into view.
        Vector4 padding = overflow > 1 ? new Vector4(0, below - fade, 0, above - fade) : Vector4.zero;
        int softness = overflow > 1 ? Mathf.RoundToInt(fade * ownerCanvas.scaleFactor * 2) : 0;
        if (edgeMask.padding != padding) edgeMask.padding = padding;
        if (edgeMask.softness.y != softness) edgeMask.softness = new Vector2Int(0, softness);
    }

    public override void SetLayoutVertical()
    {
        float top = padding.top + Mathf.Max(0, (ViewportHeight - rowsHeight) * .5f);
        for (int row = 0; row < rowHeights.Count; row++)
        {
            for (int i = row * columns; i < Mathf.Min((row + 1) * columns, rectChildren.Count); i++)
                SetChildAlongAxis(rectChildren[i], 1, top, rowHeights[row]);
            top += rowHeights[row] + spacing;
        }
    }
}
