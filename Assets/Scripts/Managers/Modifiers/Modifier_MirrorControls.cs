using System;

[Serializable]
public class Modifier_MirrorControls : ModifierBase
{
    public Modifier_MirrorControls()
    {
        multiplier = 1f;
        isExclusive = false;
    }

    public override void Enabled() { }

    public InputManager.Direction MapDirection(InputManager.Direction direction)
    {
        switch (direction)
        {
            case InputManager.Direction.Up:
                return InputManager.Direction.Down;
            case InputManager.Direction.Down:
                return InputManager.Direction.Up;
            case InputManager.Direction.Left:
                return InputManager.Direction.Right;
            case InputManager.Direction.Right:
                return InputManager.Direction.Left;
            default:
                return direction;
        }
    }
}
