using UnityEngine;
using System;

[Serializable]
public class Modifier_Brutal: ModifierBase
{
    public Modifier_Brutal()
    {
        multiplier = 1.5f;
        isExclusive = true;
    }
  

    public override void Enabled()
    {
        ObstacleSpawner obstacleSpawner = GameObject.Find("ObstacleSpawner").GetComponent<ObstacleSpawner>(); //temp solution
        obstacleSpawner.hideObstacles = true;
    }
}
