using UnityEngine;

/// <summary>
/// Restarts the level the second the player fails an obstacle
/// </summary>
[System.Serializable]
public class QuickResetModifier : ModifierBase
{

    public QuickResetModifier()
    {
        multiplier = 1.5f;
    }



    public override void Enabled()
    {
        // no disable hook, so take the old one off before adding it again or they stack up
        ObstacleBase.OnObstacleResolved -= HandleResolved;
        ObstacleBase.OnObstacleResolved += HandleResolved;
    }

    private static void HandleResolved(ObstacleBase obstacle, ObstacleResult result, float accuracy)
    {
        if (result == ObstacleResult.Success || GameManager.Instance == null)
        {
            return;
        }

        // the database keeps this alive between runs so the subscription hangs around,
        // checking the list is what stops a later run resetting when the mod is off
        if (!IsSelected())
        {
            return;
        }

        Debug.Log("quick reset, " + result);
        GameManager.Instance.RestartGame();
    }

    private static bool IsSelected()
    {
        ModifierManager manager = Object.FindFirstObjectByType<ModifierManager>();

        if (manager == null || manager.activeModifiers == null)
        {
            return false;
        }

        foreach (ModifierBase modifier in manager.activeModifiers)
        {
            if (modifier is QuickResetModifier)
            {
                return true;
            }
        }

        return false;
    }
}