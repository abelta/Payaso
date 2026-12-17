using UnityEngine;

public enum ActionType
{
    MoveInput,
    Attack,
    Hurt,
    Tick
}

public readonly struct PlayerAction
{
    public readonly ActionType Type;
    public readonly Vector2 MoveVector;
    public readonly float Duration;
    public readonly bool Flipped;
    public readonly float DeltaTime;

    private PlayerAction(
        ActionType type,
        Vector2 moveVector = default,
        float duration = 0f,
        bool flipped = false,
        float deltaTime = 0f)
    {
        Type = type;
        MoveVector = moveVector;
        Duration = duration;
        Flipped = flipped;
        DeltaTime = deltaTime;
    }

    public static PlayerAction Move(Vector2 input) => new PlayerAction(ActionType.MoveInput, moveVector: input);
    public static PlayerAction Attack() => new PlayerAction(ActionType.Attack);
    public static PlayerAction Hurt(float duration, bool flipped) => new PlayerAction(ActionType.Hurt, duration: duration, flipped: flipped);
    public static PlayerAction Tick(float deltaTime) => new PlayerAction(ActionType.Tick, deltaTime: deltaTime);
}

public readonly struct PlayerState
{
    public readonly Vector2 MoveDirection;
    public readonly Vector2 FacingDirection;
    public readonly string CurrentAnim;
    public readonly string FacingSuffix; // "Up", "SideUp", "Side", "SideDown", or "Down"
    public readonly bool Flipped;
    public readonly float HurtRemaining;

    public bool IsHurt => HurtRemaining > 0f;

    public PlayerState(
        Vector2 moveDirection,
        Vector2 facingDirection,
        string currentAnim,
        string facingSuffix,
        bool flipped = false,
        float hurtRemaining = 0f)
    {
        MoveDirection = moveDirection;
        FacingDirection = facingDirection;
        CurrentAnim = currentAnim;
        FacingSuffix = facingSuffix;
        Flipped = flipped;
        HurtRemaining = hurtRemaining;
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

                if (state.IsHurt)
                {
                    // Movement input is buffered while hurt, but the hurt animation and flip stay active.
                    return new PlayerState(
                        snapped8Way,
                        newFacing,
                        state.CurrentAnim,
                        state.FacingSuffix,
                        state.Flipped,
                        state.HurtRemaining
                    );
                }

                return UpdateVisualState(new PlayerState(
                    snapped8Way,
                    newFacing,
                    state.CurrentAnim,
                    state.FacingSuffix,
                    state.Flipped
                ));
            }

            case ActionType.Hurt:
            {
                return new PlayerState(
                    state.MoveDirection,
                    state.FacingDirection,
                    "Hurt",
                    state.FacingSuffix,
                    action.Flipped,
                    Mathf.Max(0f, action.Duration)
                );
            }

            case ActionType.Tick:
            {
                if (!state.IsHurt) return state;

                float remaining = state.HurtRemaining - action.DeltaTime;
                if (remaining > 0f)
                {
                    return new PlayerState(
                        state.MoveDirection,
                        state.FacingDirection,
                        state.CurrentAnim,
                        state.FacingSuffix,
                        state.Flipped,
                        remaining
                    );
                }

                return UpdateVisualState(new PlayerState(
                    state.MoveDirection,
                    state.FacingDirection,
                    state.CurrentAnim,
                    state.FacingSuffix,
                    state.Flipped,
                    0f
                ));
            }

            case ActionType.Attack:
                // Hurt takes priority over attacking.
                if (state.IsHurt) return state;
                return state;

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
            flipped,
            state.HurtRemaining
        );
    }
}
