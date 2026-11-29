using UnityEngine;

public class ModifierManager : MonoBehaviour
{
    public static ModifierManager Instance { get; private set; }

    public ModifierBase[] activeModifiers;

    private void OnEnable()
    {
        // set before Enabled runs so a mod can check this during its own startup
        Instance = this;

        ModifierMenu.ApplySelection(this);
        if (activeModifiers == null) return;
        foreach (ModifierBase modifier in activeModifiers)
        {
            if (modifier != null) modifier.Enabled();
        }
    }

    private void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    // lets other scripts ask if a mod is on instead of mods pushing into them.
    // false outside a level since this only exists while one is loaded
    public static bool IsActive<T>() where T : ModifierBase
    {
        if (Instance == null || Instance.activeModifiers == null) return false;

        foreach (ModifierBase modifier in Instance.activeModifiers)
        {
            if (modifier is T) return true;
        }

        return false;
    }
}