using System;
using UnityEngine;

[Serializable]
public class Modifier_BatteryLife : ModifierBase
{
    [Min(1)] public int startingCharges = 3;
    [NonSerialized] private int remainingCharges;
    [NonSerialized] private bool initialized;

    Modifier_BatteryLife()
    {
        multiplier = 1.5f;
        isExclusive = true;
    }

    public int RemainingCharges => remainingCharges;
    public bool IsInitialized => initialized;
    public bool IsDepleted => initialized && remainingCharges <= 0;

    // The gameplay integration decides what happens when the battery runs out.
    // This class does not end the game or subscribe to obstacle events itself.
    public event Action OnDepleted;

    public override void Enabled()
    {
        ResetBattery();
    }

    // Call at the beginning of each new run, including retries.
    public void ResetBattery()
    {
        remainingCharges = Mathf.Max(1, startingCharges);
        initialized = true;
    }

    // Forward each resolved player obstacle exactly once, only while selected.
    // Returns true if this result spent a charge.
    public bool ApplyObstacleResult(ObstacleResult result)
    {
        if (!initialized || IsDepleted)
            return false;

        switch (result)
        {
            case ObstacleResult.TooEarly:
            case ObstacleResult.TooLate:
            case ObstacleResult.WrongInput:
            case ObstacleResult.Missed:
                break;
            default:
                // Success (including zero accuracy) and None cost nothing.
                return false;
        }

        remainingCharges--;

        // Further results are ignored at zero, so this fires once per depletion.
        if (remainingCharges == 0)
            OnDepleted?.Invoke();

        return true;
    }
}
