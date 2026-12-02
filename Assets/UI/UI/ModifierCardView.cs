using UnityEngine;
using UnityEngine.UI;

public class ModifierCardView : MonoBehaviour
{
    private Text title, badge, explanation, state;
    private RawImage icon;
    private Color accent;

    public void Configure(string heading, string category, string description, Color color, string iconName = null)
    {
        var artwork = iconName == null ? null : Resources.Load<Texture2D>("ModifierIcons/" + iconName);
        if (artwork != null)
        {
            icon = new GameObject("Modifier icon", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            icon.transform.SetParent(transform, false);
            icon.texture = artwork;
            icon.raycastTarget = false;
            icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(.5f, 1);
            icon.rectTransform.pivot = new Vector2(0, 1);
            icon.rectTransform.sizeDelta = new Vector2(56, 56);
        }
        var original = GetComponentInChildren<Text>(true);
        title = CreateText(original, "Title", 28, FontStyle.Bold);
        badge = CreateText(original, "Badge", 14, FontStyle.Bold);
        explanation = CreateText(original, "Description", 16, FontStyle.Normal);
        state = CreateText(original, "Selection", 14, FontStyle.Bold);
        original.gameObject.SetActive(false);
        title.text = heading;
        badge.text = category;
        explanation.text = description;
        accent = color;
        title.color = badge.color = accent;
        var button = GetComponent<Button>();
        var colors = button.colors;
        // The custom paper mesh must remain opaque, including its triangle joins.
        colors.disabledColor = Color.white;
        button.colors = colors;
        SetState(false, null);
    }

    private Text CreateText(Text original, string label, int size, FontStyle style)
    {
        var text = Instantiate(original, transform);
        text.name = label;
        text.gameObject.SetActive(true);
        text.fontSize = size;
        // Bubble Circuit already has a heavy face; synthetic bold muddies its edges.
        text.fontStyle = FontStyle.Normal;
        text.resizeTextForBestFit = false;
        text.supportRichText = false;
        text.alignment = TextAnchor.UpperLeft;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(.5f, 1);
        text.rectTransform.pivot = new Vector2(.5f, 1);
        return text;
    }

    public float Arrange(float width)
    {
        if (title == null) return 170;
        float innerWidth = Mathf.Max(100, width * .68f);
        float top = 50;
        if (icon != null) icon.rectTransform.anchoredPosition = new Vector2(-innerWidth / 2, -top);
        foreach (var label in new[] { title, badge, explanation, state })
        {
            float inset = icon != null && (label == title || label == badge) ? 66 : 0;
            label.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, innerWidth - inset);
            float height = Mathf.Ceil(label.preferredHeight);
            if (label == state) height = Mathf.Max(height, 40);
            label.rectTransform.sizeDelta = new Vector2(innerWidth - inset, height);
            label.rectTransform.anchoredPosition = new Vector2(inset / 2, -top);
            top += height + (label == title ? 4 : 10);
            if (label == badge && icon != null) top = Mathf.Max(top, 116);
        }
        return top + 45;
    }

    public void SetState(bool selected, string blockedBy)
    {
        state.text = blockedBy != null ? "Unavailable with " + blockedBy : selected ? "ON - SELECTED" : "OFF - TAP TO SELECT";
        state.color = selected ? accent : new Color32(25, 54, 65, 255);
        GetComponent<Button>().interactable = blockedBy == null;
        GetComponent<Button>().targetGraphic.color = blockedBy != null ? new Color32(203, 198, 181, 255)
            : selected ? new Color32(255, 211, 107, 255) : new Color32(255, 240, 208, 255);
    }
}
