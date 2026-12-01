using System.Collections.Generic;
using RobotRhythm.UI;
using UnityEngine;
using UnityEngine.UI;

public class ModifierMenu : MonoBehaviour
{
    public UIManager ui;
    public UiController preferences;
    public GameObject panel, levelPanel;
    public RectTransform options;
    public Button optionTemplate;
    public Text summary;
    public Button playButton;
    public Text browseHint;
    [System.Serializable]
    public class Description
    {
        public string modifierType;
        public string title;
        public string badge;
        public Color accent = new Color32(173, 48, 33, 255);
        [TextArea] public string explanation;
        [Tooltip("Exact modifier class names that cannot be selected with this card.")]
        public string[] incompatibleTypes;
    }
    public Description[] descriptions;
    private string scenePath;
    private readonly List<ModifierBase> selected = new List<ModifierBase>();
    private static ModifierBase[] selection;
    private readonly List<ModifierBase> available = new List<ModifierBase>();
    private readonly Dictionary<ModifierBase, ModifierCardView> cards = new Dictionary<ModifierBase, ModifierCardView>();
    private readonly Dictionary<ModifierBase, string> titles = new Dictionary<ModifierBase, string>();

    public static bool HasModifiers => selection != null && selection.Length > 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSelection() { selection = null; }

    public static void UseStandard() { selection = new ModifierBase[0]; }

    public static void ApplySelection(ModifierManager manager)
    {
        if (selection != null) manager.activeModifiers = (ModifierBase[])selection.Clone();
    }

    public void Open(string path)
    {
        if (ui.IsTransitioning) return;
        scenePath = path;
        selected.Clear();
        cards.Clear();
        titles.Clear();
        available.Clear();
        foreach (Transform child in options)
            if (child != optionTemplate.transform) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        var database = ModifierDatabase.Instance;
        var types = new HashSet<System.Type>();
        if (database != null && database.modifierLoader != null)
            foreach (var modifier in database.modifierLoader)
                if (modifier != null && types.Add(modifier.GetType())) available.Add(modifier);
        if (database != null)
        {
            var extraTypes = new List<string>(database.ModifierLibrary.Keys);
            extraTypes.Sort(System.StringComparer.Ordinal);
            foreach (var key in extraTypes)
            {
                var modifier = database.ModifierLibrary[key];
                if (modifier != null && types.Add(modifier.GetType())) available.Add(modifier);
            }
        }
        foreach (var modifier in available)
        {
            var button = Instantiate(optionTemplate, options);
            button.gameObject.SetActive(true);
            string label = System.Text.RegularExpressions.Regex.Replace(modifier.GetType().Name.Replace("Modifier_", "").Replace("Modifier", ""), "(?<=[a-z])(?=[A-Z])", " ").Replace("_", " ");
            string explanation = "Select to enable this modifier for the run.";
            string badge = "CHALLENGE";
            Color accent = new Color32(173, 48, 33, 255);
            if (descriptions != null) foreach (var description in descriptions)
                if (description.modifierType == modifier.GetType().Name)
                {
                    label = description.title;
                    badge = description.badge;
                    accent = description.accent;
                    explanation = description.explanation;
                    break;
                }
            if (modifier is Modifier_BatteryLife battery)
                explanation = "Start with " + Mathf.Max(1, battery.startingCharges) + " charges. Failed obstacles cost a charge. The run ends when they run out.";
            var card = button.gameObject.AddComponent<ModifierCardView>();
            card.Configure(label, badge, explanation, accent, modifier.GetType().Name);
            cards.Add(modifier, card);
            titles.Add(modifier, label);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                if (selected.Contains(modifier)) selected.Remove(modifier);
                else if (BlockedBy(modifier) == null) selected.Add(modifier);
                RefreshCards();
                RefreshSummary();
                preferences.PlayClick();
            });
        }
        RefreshCards();
        if (playButton != null) playButton.interactable = !string.IsNullOrEmpty(scenePath);
        var scroll = options.GetComponentInParent<ScrollRect>();
        if (scroll != null) scroll.StopMovement();
        RefreshSummary();
        ui.SwitchMenuContent(levelPanel, panel);
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(options);
        if (scroll != null) scroll.verticalNormalizedPosition = 1;
    }

    private string BlockedBy(ModifierBase candidate)
    {
        foreach (var other in selected)
            if (other != candidate && Conflicts(candidate, other)) return titles[other];
        return null;
    }

    private bool Conflicts(ModifierBase first, ModifierBase second)
    {
        if ((first is Modifier_BatteryLife && second is QuickResetModifier) ||
            (second is Modifier_BatteryLife && first is QuickResetModifier)) return true;
        if (descriptions != null) foreach (var description in descriptions)
        {
            if (description.incompatibleTypes == null) continue;
            string other = description.modifierType == first.GetType().Name ? second.GetType().Name
                : description.modifierType == second.GetType().Name ? first.GetType().Name : null;
            if (other != null && System.Array.IndexOf(description.incompatibleTypes, other) >= 0) return true;
        }
        return false;
    }

    private void RefreshCards()
    {
        foreach (var entry in cards) entry.Value.SetState(selected.Contains(entry.Key), BlockedBy(entry.Key));
        LayoutRebuilder.MarkLayoutForRebuild(options);
    }

    void RefreshSummary()
    {
        summary.text = string.IsNullOrEmpty(scenePath)
            ? "Choose a level other than Tutorial to play with modifiers."
            : selected.Count == 0 ? "No modifiers selected. This will be a standard run."
            : selected.Count + " selected. This run won't update standard records.";
    }

    public void Back()
    {
        if (ui.IsTransitioning) return;
        preferences.PlayBackClick();
        ui.SwitchMenuContent(panel, levelPanel);
    }

    public void Play()
    {
        if (ui.IsTransitioning || string.IsNullOrEmpty(scenePath)) return;
        selection = selected.ToArray();
        preferences.PlayClick();
        panel.SetActive(false);
        ui.StartLevel(scenePath);
    }
}

