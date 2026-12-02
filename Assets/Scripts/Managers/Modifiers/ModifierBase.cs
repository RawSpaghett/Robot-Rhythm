using UnityEngine;

[System.Serializable]
public abstract class ModifierBase
{
    public abstract void Enabled();
    public virtual float multiplier => 1f;
    public virtual bool isExclusive => false;
}
