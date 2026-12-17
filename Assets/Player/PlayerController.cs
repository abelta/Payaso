using System;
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
    public bool HasBaloon { get; private set; }
    public float Health = 100f;
    public Vector2 FacingDirection => _state.FacingDirection;

    public event Action<Vector2> AttackPerformed;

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

        if (action.Type == ActionType.Attack)
        {
            _spriteRenderer.flipX = _state.Flipped;
            _animator.Play($"Punch{_state.FacingSuffix}", 0, 0f);
            AttackPerformed?.Invoke(_state.FacingDirection);
        }
        else if (_state.CurrentAnim != previousState.CurrentAnim || _state.Flipped != previousState.Flipped)
        {
            SyncVisuals();
        }
    }

    private void SyncVisuals()
    {
        _spriteRenderer.flipX = _state.Flipped;

        if (!_animator.GetCurrentAnimatorStateInfo(0).IsTag("Punch"))
        {
            _animator.Play(_state.CurrentAnim);
        }
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _state.MoveDirection * moveSpeed;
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
