using UnityEngine;

public enum ActionType
{
    MoveInput,
    Attack
}

public readonly struct PlayerAction
{
    public readonly ActionType Type;
    public readonly Vector2 MoveVector;

    private PlayerAction(ActionType type, Vector2 moveVector = default)
    {
        Type = type;
        MoveVector = moveVector;
    }

    public static PlayerAction Move(Vector2 input) => new PlayerAction(ActionType.MoveInput, input);
    public static PlayerAction Attack() => new PlayerAction(ActionType.Attack);
}

public readonly struct PlayerState
{
    public readonly Vector2 MoveDirection;
    public readonly Vector2 FacingDirection;
    public readonly string CurrentAnim;
    public readonly string FacingSuffix; // "Up", "SideUp", "Side", "SideDown", or "Down"
    public readonly bool Flipped;

    public PlayerState(
        Vector2 moveDirection,
        Vector2 facingDirection,
        string currentAnim,
        string facingSuffix,
        bool flipped = false)
    {
        MoveDirection = moveDirection;
        FacingDirection = facingDirection;
        CurrentAnim = currentAnim;
        FacingSuffix = facingSuffix;
        Flipped = flipped;
    }

    public static PlayerState Initial => new PlayerState(Vector2.zero, Vector2.down, "Down", "Down");
}

public static class PlayerReducer
{
    public static PlayerState Reduce(PlayerState state, PlayerAction action)
    {
        switch (action.Type)
        {
            case ActionType.MoveInput:
            {
                Vector2 snapped8Way = SnapTo8Directions(action.MoveVector);
                Vector2 newFacing = snapped8Way.sqrMagnitude > 0.01f ? snapped8Way : state.FacingDirection;

                return UpdateVisualState(new PlayerState(
                    snapped8Way,
                    newFacing,
                    state.CurrentAnim,
                    state.FacingSuffix,
                    state.Flipped
                ));
            }

            default:
                return state;
        }
    }

    private static Vector2 SnapTo8Directions(Vector2 rawInput)
    {
        if (rawInput.sqrMagnitude < 0.01f) return Vector2.zero;

        float angle = Mathf.Atan2(rawInput.y, rawInput.x);
        float octant = Mathf.Round(8f * angle / (2f * Mathf.PI) + 8f) % 8f;
        float snappedAngle = octant * (Mathf.PI / 4f);

        return new Vector2(Mathf.Cos(snappedAngle), Mathf.Sin(snappedAngle)).normalized;
    }

    private static PlayerState UpdateVisualState(PlayerState state)
    {
        string suffix = "Down";
        bool flipped = false;

        bool hasX = Mathf.Abs(state.FacingDirection.x) > 0.1f;
        bool isUp = state.FacingDirection.y > 0.1f;
        bool isDown = state.FacingDirection.y < -0.1f;

        if (hasX)
        {
            flipped = state.FacingDirection.x < 0f;

            if (isUp) suffix = "SideUp";
            else if (isDown) suffix = "SideDown";
            else suffix = "Side";
        }
        else if (isUp)
        {
            suffix = "Up";
        }
        else
        {
            suffix = "Down";
        }

        // Movement animations use "UpSide" for diagonals (not "SideUp") and have no "SideDown" clip.
        string moveAnim = "Down";
        if (state.MoveDirection.sqrMagnitude >= 0.01f)
        {
            switch (suffix)
            {
                case "SideUp": moveAnim = "UpSide"; break;
                case "SideDown": moveAnim = "Side"; break;
                default: moveAnim = suffix; break;
            }
        }

        return new PlayerState(
            state.MoveDirection,
            state.FacingDirection,
            moveAnim,
            suffix,
            flipped
        );
    }
}
