using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;

    private PlayerState _state = PlayerState.Initial;
    private Rigidbody2D _rb;
    private Animator _animator;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _rb.gravityScale = 0f;
    }

    public void Dispatch(PlayerAction action)
    {
        PlayerState previousState = _state;
        _state = PlayerReducer.Reduce(_state, action);

        if (_state.CurrentAnim != previousState.CurrentAnim)
        {
            SyncVisuals();
        }
    }

    // Input System Event
    public void OnMove(InputAction.CallbackContext context)
    {
        Dispatch(PlayerAction.Move(context.ReadValue<Vector2>()));
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _state.MoveDirection * moveSpeed;
    }

    private void SyncVisuals()
    {
        _animator.Play(_state.CurrentAnim);
    }

    public void OnMove(InputValue value)
    {
        Dispatch(PlayerAction.Move(value.Get<Vector2>()));
    }
}
