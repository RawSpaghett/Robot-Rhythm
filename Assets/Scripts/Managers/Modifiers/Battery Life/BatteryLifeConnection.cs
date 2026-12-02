using UnityEngine;

public class BatteryLifeConnection : MonoBehaviour
{
    [SerializeField] private ModifierManager modifierManager;
    [SerializeField] private Sprite playerMissPose;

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

        // The third hit ends input. Hide the cue before it can pick up the next obstacle.
        foreach (var warning in FindObjectsByType<HazardWarningUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (warning.gameObject.scene == gameObject.scene)
                warning.enabled = false;

        // Misses already play the impact in ObstacleBase before it publishes the result.
        if (result != ObstacleResult.Missed && FXManager.Instance != null)
            FXManager.Instance.PlaySFX("fail");

        var clip = AudioFXDatabase.Instance != null ? AudioFXDatabase.Instance.GetClip("fail") : null;
        finishAt = Time.time + Mathf.Max(.35f, clip != null ? clip.length : 0f) + .08f;
        endRequested = true;
        finishAt = Mathf.Max(finishAt, Time.time + 3.4f);
        StartCoroutine(StopDeliveryLine());
    }

    private System.Collections.IEnumerator StopDeliveryLine()
    {
        // Let every listener finish processing the impact before taking over the visuals.
        yield return null;
        var scene = gameObject.scene;
        foreach (var layer in FindObjectsByType<ScrollingLayer>(FindObjectsSortMode.None))
            if (layer.gameObject.scene == scene) layer.enabled = false;
        foreach (var spawner in FindObjectsByType<ObstacleSpawner>(FindObjectsSortMode.None))
            if (spawner.gameObject.scene == scene) spawner.enabled = false;

        var player = FindFirstObjectByType<PlayerController>();
        if (player == null || player.gameObject.scene != scene) yield break;
        player.enabled = false;
        var playerBody = player.VisualRenderer;
        if (playerBody == null) yield break;
        var playerActions = playerBody.GetComponentInParent<ActionManager>();
        if (playerActions != null) playerActions.enabled = false;

        foreach (var teammate in FindObjectsByType<RobotTeammate>(FindObjectsSortMode.None))
        {
            if (teammate.gameObject.scene != scene) continue;
            teammate.enabled = false;
            var actions = teammate.GetComponent<ActionManager>();
            if (actions == null || actions.VisualRenderer == null) continue;
            actions.enabled = false;
            StartCoroutine(BrakeAndLookBack(actions, playerBody));
        }
        var fx = FXManager.Instance;
        var squeal = Resources.Load<AudioClip>("BatteryBrakeSqueal");
        if (fx != null && squeal != null && fx.TryGetComponent<AudioSource>(out var speaker))
            speaker.PlayOneShot(squeal, .7f);

        yield return new WaitForSeconds(.95f);
        if (playerMissPose != null)
            playerBody.sprite = playerMissPose;
    }

    private System.Collections.IEnumerator BrakeAndLookBack(ActionManager actions, SpriteRenderer player)
    {
        var body = actions.VisualRenderer;
        var brake = actions.BrakeFrames;
        var angry = actions.AngryFrames;
        var origin = body.transform.position;
        float forward = Mathf.Sign(origin.x - player.bounds.center.x);
        const float skidTime = .49f;
        for (float t = 0; t < skidTime; t += Time.deltaTime)
        {
            float u = t / skidTime;
            body.transform.position = origin + Vector3.right * (forward * body.bounds.size.y * .09f * u * (2 - u));
            if (brake != null && brake.Length > 0)
                body.sprite = brake[Mathf.Min((int)(u * brake.Length), brake.Length - 1)];
            yield return null;
        }
        body.flipX = !body.flipX;
        if (angry != null && angry.Length > 0)
        {
            // Settle on the expression halfway through the reaction, before its recovery frames.
            int hold = angry.Length / 2;
            for (int i = 0; i <= hold; i++)
            {
                body.sprite = angry[i];
                yield return new WaitForSeconds(.30f / (hold + 1));
            }
        }
        var bubble = AddReactionSprite(body, "BatteryAnnoyed");
        if (bubble == null) yield break;
        var bounds = body.sprite.bounds;
        float height = bounds.size.y;
        float scale = height * .49f / bubble.sprite.bounds.size.x;
        bubble.transform.localPosition = new Vector3(0, bounds.max.y + height * .20f, 0);
        for (float t = 0; t < .14f; t += Time.deltaTime)
        {
            bubble.transform.localScale = Vector3.one * (scale * Mathf.SmoothStep(.68f, 1f, t / .14f));
            yield return null;
        }
        bubble.transform.localScale = Vector3.one * scale;
    }

    private static SpriteRenderer AddReactionSprite(SpriteRenderer actor, string resource)
    {
        var sprite = Resources.Load<Sprite>(resource);
        if (sprite == null) return null;
        var reaction = new GameObject(resource).AddComponent<SpriteRenderer>();
        reaction.transform.SetParent(actor.transform, false);
        reaction.sprite = sprite;
        reaction.sortingLayerID = actor.sortingLayerID;
        reaction.sortingOrder = actor.sortingOrder + 1;
        return reaction;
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
