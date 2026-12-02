using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(200)]
public class BatteryLifeDisplay : MonoBehaviour
{
    private RawImage indicator;
    private RectTransform hud;
    private Canvas canvas;
    private PlayerController player;
    private Camera sceneCamera;
    private readonly Texture2D[] charges = new Texture2D[4];

    private void Awake()
    {
        hud = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>().rootCanvas;
        indicator = new GameObject("Player battery", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        indicator.transform.SetParent(hud, false);
        indicator.raycastTarget = false;
        indicator.rectTransform.sizeDelta = new Vector2(68, 68);
        indicator.enabled = false;
        for (int i = 0; i < charges.Length; i++)
            charges[i] = Resources.Load<Texture2D>("ModifierIcons/Charge" + i);
    }

    private void LateUpdate()
    {
        var manager = ModifierManager.Instance;
        if (manager != null && manager.activeModifiers != null)
            foreach (var modifier in manager.activeModifiers)
                if (modifier is Modifier_BatteryLife battery && battery.IsInitialized)
                {
                    FollowPlayer(battery);
                    return;
                }
        indicator.enabled = false;
    }

    private void FollowPlayer(Modifier_BatteryLife battery)
    {
        if (player == null) player = FindFirstObjectByType<PlayerController>();
        if (sceneCamera == null) sceneCamera = Camera.main;
        var body = player != null ? player.VisualRenderer : null;
        indicator.enabled = body != null && sceneCamera != null;
        if (!indicator.enabled) return;
        var bounds = body.bounds;
        var screen = sceneCamera.WorldToScreenPoint(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z));
        var uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(hud, screen, uiCamera, out var local);
        indicator.rectTransform.localPosition = local + Vector2.down * 18;
        int charge = Mathf.CeilToInt(3f * battery.RemainingCharges / Mathf.Max(1, battery.startingCharges));
        indicator.texture = charges[Mathf.Clamp(charge, 0, 3)];
    }
}
