using UnityEngine;

public class BatteryLifeConnection : MonoBehaviour
{
    [SerializeField] private ModifierManager modifierManager;

    private float finishAt;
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
            endRequested || endHandled)
            return;

        var battery = FindSelectedBattery();
        if (battery == null || !battery.ApplyObstacleResult(result) || !battery.IsDepleted)
            return;

        // Misses already play the impact in ObstacleBase before it publishes the result.
        if (result != ObstacleResult.Missed && FXManager.Instance != null)
            FXManager.Instance.PlaySFX("fail");

        var clip = AudioFXDatabase.Instance != null ? AudioFXDatabase.Instance.GetClip("fail") : null;
        finishAt = Time.time + Mathf.Max(.35f, clip != null ? clip.length : 0f) + .08f;
        endRequested = true;
    }
    private void LateUpdate()
    {
        if (!endRequested || endHandled || Time.time < finishAt)
            return;

        // Leave the empty battery visible until the final impact has played.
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