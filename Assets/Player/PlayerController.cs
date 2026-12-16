using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;

    private PlayerState _state = PlayerState.Initial;
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    public bool HasGlove { get; private set; }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _rb.gravityScale = 0f;
        _spriteRenderer = GetComponent<SpriteRenderer>();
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
    /*
    public void OnMove(InputAction.CallbackContext context)
    {
        Dispatch(PlayerAction.Move(context.ReadValue<Vector2>()));
    }
    */

    private void FixedUpdate()
    {
        _rb.linearVelocity = _state.MoveDirection * moveSpeed;
    }

    private void SyncVisuals()
    {
        _animator.Play(_state.CurrentAnim);
        _spriteRenderer.flipX = _state.Flipped;
    }

    public void OnMove(InputValue value)
    {
        Dispatch(PlayerAction.Move(value.Get<Vector2>()));
    }

    public void OnAttack(InputValue value)
    {
        Debug.Log("ON ATTACK");
        Dispatch(PlayerAction.Attack());
    }

    public void ActivateGlove() { HasGlove = true; }
}
