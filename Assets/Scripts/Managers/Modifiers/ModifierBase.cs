using UnityEngine;

[System.Serializable]
public class ModifierBase
{
    public virtual void Enabled() { }
    public float multiplier = 1f;
    public bool isExclusive = false;
}
