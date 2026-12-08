using System.Collections.Generic;
using UnityEngine;

// Goes through a beatmap's obstacle list and spawns them at the right time
public class ObstacleSpawner : MonoBehaviour
{
    // How far an obstacle goes off screen before despawning
    private const float despawnBeats = 2f;
    private const float gizmoHalfHeight = 3f;

    // Where the player is placed/obstacles arrival point
    public float hitLineX = -4f;

    // how many world units the level travels in a beat
    public float distancePerBeat = 3f;

    [SerializeField] private float QOLoffset = 0.1f;

    // How many beats before the hit time that an obstacle spawns
    public float spawnTime = 4f;

    public float groundY;
    [System.Serializable]
    public class ObstacleSprite
    {
        public ObstacleType Type;
        public Sprite Sprite;
        [Min(0f)] public float bobHeight;
        [Min(0f)] public float bobCyclesPerBeat;
        [Tooltip("Enable a stage-specific loop. Off keeps this stage's static sprite, even if the prefab has an animation.")]
        public bool UseAnimation;
        public SpriteSheetSequence AnimationSheet = new SpriteSheetSequence();
        [Min(0.01f)] public float FramesPerSecond = 12f;
    }

    [Header("Art")]
    public ObstacleSprite[] levelSprites = new ObstacleSprite[0];
    
    [Header("Modifiers")]
    [Tooltip("Types the random obstacles modifier swaps between. A charted obstacle is only randomized if its type is in here.")]
    public ObstacleType[] randomPool = new ObstacleType[0];

    // set by the random obstacles modifier when the level loads, resets with the scene
    public bool randomizeObstacles;
    
    [Header("Timing")]
    [SerializeField] private RhythmManager rhythmManager;
    private bool levelFinished;
    // Sorted copy of the beat map list, editor adds in click order so it is sorted to beat order
    private List<ObstaclePlacement> obstacles;

    // gets the next obstacle up in the list 
    private int nextIndex;

    // the modifier flag arrives after Start on an additive load, so the swap waits for the first Update
    private bool randomizeApplied;

    private List<ActiveObstacle> active = new List<ActiveObstacle>();

    // Pairs the object with the beat it is on since the object doesnt know
    private class ActiveObstacle
    {
        public Transform Transform;
        public float TargetBeat;
        public ObstacleSprite Art;
        public ObstacleBase Obstacle;
    }

    void Start()
    {
        if (rhythmManager == null)
            rhythmManager = RhythmManager.Instance;
        if (rhythmManager == null || rhythmManager.beatMap == null)
        {
            Debug.LogError("ObstacleSpawner needs a rhythm manager with a beatmap.", this);
            enabled = false;
            return;
        }
        BeatMap beatMap = rhythmManager.beatMap;
        
        obstacles = CopyObstacles(beatMap.Obstacles);
        obstacles.Sort(CompareByBeat);
    }

    
    // ObstaclePlacement is a class, so copying the list alone would still point at the BeatMap's
    // own objects. Real copies keep runtime changes out of the saved chart.
    private static List<ObstaclePlacement> CopyObstacles(List<ObstaclePlacement> source)
    {
        List<ObstaclePlacement> copies = new List<ObstaclePlacement>(source.Count);

        foreach (ObstaclePlacement placement in source)
        {
            ObstaclePlacement copy = new ObstaclePlacement();
            copy.Type = placement.Type;
            copy.Beat = placement.Beat;
            copies.Add(copy);
        }

        return copies;
    }

    // Keeps every beat and only changes what shows up on it.
    private void RandomizeObstacleTypes()
    {
        if (randomPool == null || randomPool.Length == 0)
        {
            Debug.LogWarning("random obstacles is on but the pool is empty", this);
            return;
        }

        int swapped = 0;

        foreach (ObstaclePlacement placement in obstacles)
        {
            if (!InRandomPool(placement.Type))
            {
                continue;
            }

            placement.Type = randomPool[Random.Range(0, randomPool.Length)];
            swapped++;
        }

        Debug.Log("randomized " + swapped + " of " + obstacles.Count);
    }

    private bool InRandomPool(ObstacleType type)
    {
        for (int i = 0; i < randomPool.Length; i++)
        {
            if (randomPool[i] == type)
            {
                return true;
            }
        }

        return false;
    }

    void Update()
    {
        if (!rhythmManager.isPlaying || Time.timeScale <= 0f || AudioListener.pause || levelFinished)
        {
            return;
        }

        double currentTime = rhythmManager.SongTime;
        float currentBeat = (float)(currentTime / rhythmManager.beatMap.SecondsPerBeat);

        // nothing has spawned yet this frame, so the list is still safe to rewrite
        if (!randomizeApplied)
        {
            randomizeApplied = true;
            if (randomizeObstacles) RandomizeObstacleTypes();
        }

        SpawnNextObstacle(currentBeat);
        MoveObstacles(currentBeat, currentTime);
        CheckLevelFinished(currentTime);
    }

    private void SpawnNextObstacle(float currentBeat)
    {
        while (nextIndex < obstacles.Count && obstacles[nextIndex].Beat - spawnTime <= currentBeat)
        {
            Spawn(obstacles[nextIndex]);
            nextIndex++;
        }
    }

    private void Spawn(ObstaclePlacement placement)
    {
        if (placement.Type == null || placement.Type.Prefab == null)
        {
            Debug.LogWarning("A beatmap entry is missing its obstacle prefab.", this);
            return;
        }
        GameObject instance = Instantiate(placement.Type.Prefab, transform);


        ActiveObstacle entry = new ActiveObstacle();
        entry.Transform = instance.transform;
        entry.Art = ChangeSprite(instance, placement.Type);
        entry.TargetBeat = placement.Beat;
        entry.Obstacle = instance.GetComponent<ObstacleBase>();
        // Cue pictures have no ObstacleBase, so they don't count as hazards.
        if (entry.Obstacle != null)
            entry.Obstacle.Prepare((placement.Beat * rhythmManager.beatMap.SecondsPerBeat) - QOLoffset);

        active.Add(entry);
    }

    // A matching level entry owns both static art and animation for this spawn.
    // Unlisted obstacle types keep their prefab defaults.
    public bool hideObstacles = false;
    private ObstacleSprite ChangeSprite(GameObject instance, ObstacleType type)
    {
        SpriteRenderer spriteRenderer = instance.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || levelSprites == null) return null;

        if (hideObstacles) //for brutal
        {
            spriteRenderer.enabled = false;
            return null;
        }
        
        for (int i = 0; i < levelSprites.Length; i++)
        {
            ObstacleSprite art = levelSprites[i];
            if (art == null || art.Type != type) continue;

            ObstacleSpriteAnimation animation = instance.GetComponent<ObstacleSpriteAnimation>();
            // Restore any previous animation BEFORE assigning the stage's static art.
            if (animation != null) animation.SetAnimationEnabled(false);

            if (art.Sprite != null)
            {
                spriteRenderer.sprite = art.Sprite;
                // Preserve the existing level-art scale handling.
                if (instance.GetComponent<RoadblockObstacle>() != null || instance.GetComponent<DuckObstacle>() != null)
                    spriteRenderer.transform.localScale = Vector3.one;
            }

            if (animation == null && art.UseAnimation)
                animation = instance.AddComponent<ObstacleSpriteAnimation>();
            if (animation != null)
            {
                animation.ConfigureForStage(spriteRenderer, art.AnimationSheet,
                    art.FramesPerSecond, art.UseAnimation);
                if (art.UseAnimation) animation.enabled = true;
            }
            return art;
        }
        return null;
    }

    private void MoveObstacles(float currentBeat, double currentTime)
    {
        float visualBeat = (float)(rhythmManager.VisualSongTime / rhythmManager.beatMap.SecondsPerBeat);
        // Counting down so when an obstacle is removed it doesnt shift the list
        for (int i = active.Count - 1; i >= 0; i--)
        {
            float beatsAway = active[i].TargetBeat - currentBeat;

            if (active[i].Obstacle != null)
                active[i].Obstacle.CheckForMiss(currentTime);

            ObstacleSprite art = active[i].Art;
            float height = groundY;
            if (art != null && art.bobHeight > 0f)
            {
                float phase = (visualBeat - active[i].TargetBeat) * art.bobCyclesPerBeat;
                height += art.bobHeight * Mathf.Sin(phase * 2f * Mathf.PI);
            }
            active[i].Transform.position = new Vector3(hitLineX + (active[i].TargetBeat - visualBeat) * distancePerBeat, height, 0f);

            if (beatsAway < -despawnBeats &&
                (active[i].Obstacle == null || active[i].Obstacle.IsResolved))
            {
                Destroy(active[i].Transform.gameObject);
                active.RemoveAt(i);
            }
        }
    }

    public ObstacleBase FindInputTarget(double inputTime)
    {
        ObstacleBase nearest = null;
        double nearestDistance = double.MaxValue;
        foreach (ActiveObstacle entry in active)
        {
            ObstacleBase obstacle = entry.Obstacle;
            if (obstacle == null || !obstacle.isActiveAndEnabled || !obstacle.IsActive)
                continue;
            obstacle.CheckForMiss(inputTime);
            if (obstacle.IsResolved || inputTime < obstacle.TargetTime - obstacle.EarlyWindow)
                continue;
            double distance = System.Math.Abs(obstacle.TargetTime - inputTime);
            if (distance < nearestDistance)
            {
                nearest = obstacle;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    public ObstacleBase GetNextObstacle()
    {
        foreach (ActiveObstacle entry in active)
            if (entry.Obstacle != null && entry.Obstacle.isActiveAndEnabled && entry.Obstacle.IsActive)
                return entry.Obstacle;
        return null;
    }

    private void CheckLevelFinished(double currentTime)
    {
        if (nextIndex < obstacles.Count || GetNextObstacle() != null ||
            currentTime + rhythmManager.beatMap.FirstBeatOffset < rhythmManager.beatMap.SongLength)
            return;
        levelFinished = true;
        if (GameManager.Instance != null && GameManager.Instance.GameplayScene == gameObject.scene)
            GameManager.Instance.EndGame();
    }

    private static int CompareByBeat(ObstaclePlacement a, ObstaclePlacement b)
    {
        return a.Beat.CompareTo(b.Beat);
    }

    // Draws the hit line so we can line up with the player
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(hitLineX, groundY - gizmoHalfHeight, 0f), new Vector3(hitLineX, groundY + gizmoHalfHeight, 0f));
    }
}