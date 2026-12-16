using UnityEngine;

public enum ActionType
{
    MoveInput,
    Attack,
}

// 1. Zero-Allocation Action Struct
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

// 2. Immutable Player State
public readonly struct PlayerState
{
    public readonly Vector2 MoveDirection; // Snapped to 8 directions, normalized
    public readonly string CurrentAnim;
    public readonly bool Flipped;

    public PlayerState(Vector2 moveDirection, string currentAnim, bool flipped = false)
    {
        MoveDirection = moveDirection;
        CurrentAnim = currentAnim;
        Flipped = flipped;
    }

    public static PlayerState Initial => new PlayerState(Vector2.zero, "Down");
}

// 3. Pure Reducer
public static class PlayerReducer
{
    public static PlayerState Reduce(PlayerState state, PlayerAction action)
    {
        switch (action.Type)
        {
            case ActionType.MoveInput:
                Vector2 snapped8Way = SnapTo8Directions(action.MoveVector);
                return UpdateAnimation(new PlayerState(
                    snapped8Way,
                    state.CurrentAnim
                ));
            case ActionType.Attack:
                Vector2 snapped8Way = state.MoveDirection;
                return UpdateAnimation(new PlayerState(
                    snapped8Way,
                    state.CurrentAnim
                ));
            default:
                return state;
        }
    }

    private static Vector2 SnapTo8Directions(Vector2 rawInput)
    {
        if (rawInput.sqrMagnitude < 0.01f) return Vector2.zero;

        // Quantize angle to nearest 45 degrees (8 directions)
        float angle = Mathf.Atan2(rawInput.y, rawInput.x);
        float octant = Mathf.Round(8f * angle / (2f * Mathf.PI) + 8f) % 8f;
        float snappedAngle = octant * (Mathf.PI / 4f);

        return new Vector2(Mathf.Cos(snappedAngle), Mathf.Sin(snappedAngle)).normalized;
    }

    private static PlayerState UpdateAnimation(PlayerState state)
    {
        string anim = "Down";
        bool flipped = false;

        if ((Mathf.Abs(state.MoveDirection.x) < 0.1f) && (Mathf.Abs(state.MoveDirection.y) < 0.1f)) {
            anim = "Down";
        }

        if (state.MoveDirection.x < -0.1f) {
            anim = "Side";
            flipped = true;
        }
        else if (state.MoveDirection.x > 0.1f) {
            anim = "Side";
            flipped = false;
        }
        
        if (state.MoveDirection.y > 0.1f) {
            anim = "Up";
            
            if (state.MoveDirection.x > 0.1f) {
                anim = "UpSide";
                flipped = false;
            } else if (state.MoveDirection.x < -0.1f) {
                anim = "UpSide";
                flipped = true;
            }
        }



        return new PlayerState(state.MoveDirection, anim, flipped);
    }
}
