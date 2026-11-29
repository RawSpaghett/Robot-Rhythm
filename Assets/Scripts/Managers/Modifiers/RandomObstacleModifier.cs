using UnityEngine;

/// <summary>
/// Turns on obstacle randomizing for the level that is loading, the spawner does the actual swap
/// </summary>
[System.Serializable]
public class RandomObstaclesModifier : ModifierBase
{
    public override void Enabled()
    {
        ObstacleSpawner spawner = Object.FindFirstObjectByType<ObstacleSpawner>();

        if (spawner == null)
        {
            Debug.LogWarning("random obstacles is on but there is no spawner in the scene");
            return;
        }

        spawner.randomizeObstacles = true;
        Debug.Log("flag set on " + spawner.gameObject.name + " in " + spawner.gameObject.scene.name);
    }
}