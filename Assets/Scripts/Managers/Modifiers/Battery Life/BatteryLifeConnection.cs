using UnityEngine;

public class BatteryLifeConnection : MonoBehaviour
{
    [SerializeField] private ModifierManager modifierManager;

    private Modifier_BatteryLife battery;
    private bool endRequested;
    private bool endHandled;

    private void OnEnable()
    {
        endRequested = false;
        endHandled = false;

        ObstacleBase.OnObstacleResolved += HandleObstacleResolved;
    }

    private void OnDisable()
    {
        ObstacleBase.OnObstacleResolved -= HandleObstacleResolved;

        if (battery != null)
            battery.OnDepleted -= HandleDepleted;

        battery = null;
        endRequested = false;
    }

    private Modifier_BatteryLife FindSelectedBattery()
    {
        if (modifierManager == null ||
            !modifierManager.isActiveAndEnabled ||
            modifierManager.activeModifiers == null)
            return null;

        foreach (ModifierBase modifier in modifierManager.activeModifiers)
        {
            if (modifier is Modifier_BatteryLife selectedBattery)
                return selectedBattery;
        }

        return null;
    }

    private void HandleObstacleResolved(
        ObstacleBase obstacle,
        ObstacleResult result,
        float accuracy)
    {
        // Only receive obstacles belonging to this gameplay scene.
        if (obstacle == null ||
            obstacle.gameObject.scene != gameObject.scene ||
            endHandled)
            return;

        Modifier_BatteryLife selectedBattery = FindSelectedBattery();

        // Connect to the selected instance, avoiding duplicate subscriptions.
        if (battery != selectedBattery)
        {
            if (battery != null)
                battery.OnDepleted -= HandleDepleted;

            battery = selectedBattery;

            if (battery != null)
                battery.OnDepleted += HandleDepleted;
        }

        if (battery != null)
            battery.ApplyObstacleResult(result);
    }

    private void HandleDepleted()
    {
        endRequested = true;
    }

    private void LateUpdate()
    {
        if (!endRequested || endHandled)
            return;

        // Allow the obstacle's scoring listeners to finish before ending.
        GameManager game = GameManager.Instance;

        if (game == null ||
            game.IsLoading ||
            !game.HasActiveGame ||
            game.GameplayScene != gameObject.scene)
            return;

        endHandled = true;
        endRequested = false;
        game.EndGame();
    }
}