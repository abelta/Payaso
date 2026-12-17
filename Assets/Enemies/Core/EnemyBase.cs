using System;
using UnityEngine;

public enum EnemyState
{
    Active,
    Hurt,
    Stunned,
    Tackle,
    Shooting,
    Dying
}

public readonly struct EnemySpawnContext
{
    public readonly Vector2 Position;
    public readonly Vector2 InitialVelocity;
    public readonly Transform Target;

    public EnemySpawnContext(Vector2 position, Vector2 initialVelocity, Transform target = null)
    {
        Position = position;
        InitialVelocity = initialVelocity;
        Target = target;
    }
}

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
public class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyDefinition definition;
    [SerializeField] private float despawnMargin = 1f;
    [SerializeField] private float deathAnimationDelay = 0.1f;
    [SerializeField] private float hurtAnimationDuration = 0.15f;
    [SerializeField] private float flipVelocityThreshold = 0.05f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private IEnemyMovement[] movements;
    private IEnemyOverrideMovement[] overrideMovements;
    private Action<EnemyBase> releaseCallback;
    private Animator animator;

    private Vector2 ricochetVelocity;
    private float stunTimer;
    private float hurtTimer;
    private float activeTime;
    private float deathTimer;
    private float shootingTimer;
    private bool isActive;
    private bool hasFacingOverride;
    private float facingOverrideX;

    public EnemyDefinition Definition => definition;
    private EnemyState _state = EnemyState.Dying;

    public int CurrentHealth { get; private set; }
    public Vector2 DesiredVelocity { get; set; }
    public Transform Target { get; private set; }
    public bool IsAlive => isActive && State != EnemyState.Dying;
    public Vector2 Position => rb != null ? rb.position : (Vector2)transform.position;
    public float HalfWidth => spriteRenderer != null ? spriteRenderer.bounds.extents.x : 0.5f;

    public event Action<EnemyBase> Spawned;
    public event Action<EnemyBase, Vector2> Hit;
    public event Action<EnemyBase> Died;

    public EnemyState State
    {
        get => _state;
        private set
        {
            if (_state == value) return;
            _state = value;
            PlayStateAnimation(_state);
        }
    }

    private void PlayStateAnimation(EnemyState state)
    {
        if (TryPlayState(state)) return;
        if (state == EnemyState.Hurt && TryPlayState(EnemyState.Stunned)) return;
    }

    private bool TryPlayState(EnemyState state)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;

        int stateHash = Animator.StringToHash(state.ToString());
        if (!animator.HasState(0, stateHash)) return false;

        animator.Play(stateHash);
        return true;
    }

    private bool HasAnimationState(EnemyState state)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;
        return animator.HasState(0, Animator.StringToHash(state.ToString()));
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        movements = GetComponents<IEnemyMovement>();
        overrideMovements = GetComponents<IEnemyOverrideMovement>();
        animator = GetComponent<Animator>();

        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public void Configure(EnemyDefinition newDefinition)
    {
        definition = newDefinition;
    }

    public void SetFacingOverride(float horizontalDirection)
    {
        hasFacingOverride = true;
        facingOverrideX = horizontalDirection;
    }

    public void TriggerShootingAnimation(float duration)
    {
        if (!isActive || State == EnemyState.Dying || State == EnemyState.Hurt || State == EnemyState.Stunned || State == EnemyState.Tackle) return;

        bool restartAnimation = State == EnemyState.Shooting;
        shootingTimer = Mathf.Max(0.01f, duration);
        State = EnemyState.Shooting;
        if (restartAnimation) PlayStateAnimation(EnemyState.Shooting);
    }

    public void SetReleaseCallback(Action<EnemyBase> callback)
    {
        releaseCallback = callback;
    }

    public void Spawn(EnemySpawnContext context)
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        State = EnemyState.Active;
        isActive = true;
        activeTime = 0f;
        CurrentHealth = definition != null ? definition.MaxHealth : 1;
        Target = context.Target;
        DesiredVelocity = Vector2.zero;
        ricochetVelocity = Vector2.zero;
        stunTimer = 0f;
        hurtTimer = 0f;
        deathTimer = 0f;
        shootingTimer = 0f;
        hasFacingOverride = false;

        transform.position = context.Position;
        rb.position = context.Position;
        rb.linearVelocity = context.InitialVelocity;

        if (movements != null)
        {
            foreach (IEnemyMovement movement in movements)
            {
                if (movement != null) movement.ResetMovement(this);
            }
        }

        if (overrideMovements != null)
        {
            foreach (IEnemyOverrideMovement movement in overrideMovements)
            {
                if (movement != null) movement.ResetMovement(this);
            }
        }

        OnSpawned(context);
        Spawned?.Invoke(this);
    }

    public void Release()
    {
        if (!isActive) return;

        isActive = false;
        hurtTimer = 0f;
        deathTimer = 0f;
        shootingTimer = 0f;
        State = EnemyState.Dying;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (releaseCallback != null)
        {
            releaseCallback(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TakeHit(int damage, Vector2 hitDirection, Vector2 hitPoint)
    {
        if (!isActive || State == EnemyState.Dying) return;
        if (damage <= 0) return;

        CurrentHealth -= damage;

        Vector2 direction = hitDirection.sqrMagnitude > 0.0001f
            ? hitDirection.normalized
            : Vector2.down;

        OnDamaged(damage, direction, hitPoint);
        Hit?.Invoke(this, direction);

        if (CurrentHealth <= 0)
        {
            Die(direction);
            return;
        }

        EnterRicochet(direction);
    }

    private void EnterRicochet(Vector2 direction)
    {
        float speed = definition != null ? definition.PunchRicochetSpeed : 6f;
        float duration = definition != null ? definition.RicochetStunDuration : 0.5f;

        bool useHurtAnim = hurtAnimationDuration > 0f && HasAnimationState(EnemyState.Hurt);
        EnemyState nextState = useHurtAnim ? EnemyState.Hurt : EnemyState.Stunned;
        bool restartAnimation = State == nextState;

        State = nextState;
        if (restartAnimation) PlayStateAnimation(nextState);

        hurtTimer = useHurtAnim ? hurtAnimationDuration : 0f;
        shootingTimer = 0f;
        ricochetVelocity = direction * speed;
        stunTimer = Mathf.Max(0.05f, duration);
        rb.linearVelocity = ricochetVelocity;
        InterruptOverrides();
    }

    private void InterruptOverrides()
    {
        if (overrideMovements == null) return;

        foreach (IEnemyOverrideMovement movement in overrideMovements)
        {
            if (movement != null) movement.Interrupt(this);
        }
    }

    private void Die(Vector2 direction)
    {
        State = EnemyState.Dying;
        hurtTimer = 0f;
        shootingTimer = 0f;
        InterruptOverrides();
        if (rb != null) rb.linearVelocity = Vector2.zero;
        OnDied(direction);
        Died?.Invoke(this);

        deathTimer = Mathf.Max(0f, deathAnimationDelay);
        if (deathTimer <= 0f) Release();
    }

    private void FixedUpdate()
    {
        if (!isActive || State == EnemyState.Dying) return;

        float dt = Time.fixedDeltaTime;
        bool hasBounds = TryGetSideBounds(out float minX, out float maxX);
        float halfWidth = HalfWidth;
        hasFacingOverride = false;

        if (State == EnemyState.Shooting)
        {
            shootingTimer -= dt;
            if (shootingTimer <= 0f)
            {
                shootingTimer = 0f;
                State = EnemyState.Active;
            }
        }

        if (State == EnemyState.Hurt || State == EnemyState.Stunned)
        {
            if (State == EnemyState.Hurt)
            {
                hurtTimer -= dt;
                if (hurtTimer <= 0f)
                {
                    hurtTimer = 0f;
                    State = EnemyState.Stunned;
                }
            }

            stunTimer -= dt;
            if (stunTimer <= 0f)
            {
                State = EnemyState.Active;
                ricochetVelocity = Vector2.zero;
            }
            else
            {
                if (hasBounds)
                {
                    Vector2 current = rb.position;
                    Vector2 predicted = current + ricochetVelocity * dt;

                    if (predicted.x - halfWidth < minX)
                    {
                        ricochetVelocity.x = Mathf.Abs(ricochetVelocity.x);
                        current.x = minX + halfWidth;
                        rb.position = current;
                    }
                    else if (predicted.x + halfWidth > maxX)
                    {
                        ricochetVelocity.x = -Mathf.Abs(ricochetVelocity.x);
                        current.x = maxX - halfWidth;
                        rb.position = current;
                    }
                }

                rb.linearVelocity = ricochetVelocity;
                ApplyFacing(ricochetVelocity);
                return;
            }
        }

        IEnemyOverrideMovement activeOverride = null;
        Vector2 velocity = Vector2.zero;

        if (overrideMovements != null)
        {
            foreach (IEnemyOverrideMovement movement in overrideMovements)
            {
                if (movement != null && movement.TickOverride(this, dt, out Vector2 overrideVelocity))
                {
                    activeOverride = movement;
                    velocity = overrideVelocity;
                    break;
                }
            }
        }

        if (activeOverride == null)
        {
            DesiredVelocity = Vector2.zero;
            if (movements != null)
            {
                foreach (IEnemyMovement movement in movements)
                {
                    if (movement != null) movement.Tick(this, dt);
                }
            }

            velocity = DesiredVelocity;
        }

        bool hitWall = false;
        if (hasBounds && velocity.sqrMagnitude > 0.0001f)
        {
            Vector2 current = rb.position;
            Vector2 predicted = current + velocity * dt;

            if (predicted.x - halfWidth < minX)
            {
                velocity.x = 0f;
                current.x = minX + halfWidth;
                rb.position = current;
                hitWall = true;
            }
            else if (predicted.x + halfWidth > maxX)
            {
                velocity.x = 0f;
                current.x = maxX - halfWidth;
                rb.position = current;
                hitWall = true;
            }
        }

        if (hitWall && activeOverride != null)
        {
            activeOverride.Interrupt(this);
            activeOverride = null;
            velocity = Vector2.zero;
        }

        if (activeOverride != null)
        {
            if (State == EnemyState.Active || State == EnemyState.Shooting)
            {
                shootingTimer = 0f;
                State = EnemyState.Tackle;
            }
        }
        else if (State == EnemyState.Tackle)
        {
            State = EnemyState.Active;
        }

        rb.linearVelocity = velocity;
        ApplyFacing(velocity);
    }

    private void ApplyFacing(Vector2 velocity)
    {
        if (spriteRenderer == null) return;

        float facingX = hasFacingOverride ? facingOverrideX : velocity.x;

        if (facingX > flipVelocityThreshold)
        {
            spriteRenderer.flipX = false;
        }
        else if (facingX < -flipVelocityThreshold)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void Update()
    {
        if (!isActive) return;

        if (State == EnemyState.Dying)
        {
            deathTimer -= Time.deltaTime;
            if (deathTimer <= 0f) Release();
            return;
        }

        activeTime += Time.deltaTime;
        if (activeTime > 0.1f) CheckDespawn();
    }

    private void CheckDespawn()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float cameraBottom = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y - despawnMargin;
        float cameraTop = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y + despawnMargin;

        if (spriteRenderer != null)
        {
            Bounds bounds = spriteRenderer.bounds;
            if (bounds.max.y < cameraBottom || bounds.min.y > cameraTop)
            {
                Release();
            }
        }
        else
        {
            float y = transform.position.y;
            if (y < cameraBottom || y > cameraTop)
            {
                Release();
            }
        }
    }

    public static bool TryGetSideBounds(out float minX, out float maxX)
    {
        if (LevelBoundaries.Instance != null)
        {
            minX = LevelBoundaries.Instance.MinX;
            maxX = LevelBoundaries.Instance.MaxX;
            return true;
        }

        Camera cam = Camera.main;
        if (cam != null)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            minX = cam.transform.position.x - halfWidth;
            maxX = cam.transform.position.x + halfWidth;
            return true;
        }

        minX = 0f;
        maxX = 0f;
        return false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void TryDamagePlayer(Collider2D other)
    {
        if (!isActive || State == EnemyState.Dying || other == null) return;
        if (!other.CompareTag("Player") && !other.transform.root.CompareTag("Player")) return;

        int damage = definition != null ? definition.ContactDamage : 0;
        if (damage <= 0) return;

        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        if (damageable == null || ReferenceEquals(damageable, this)) return;

        Vector2 direction = ((Vector2)(other.transform.position - transform.position)).normalized;
        damageable.TakeHit(damage, direction, other.ClosestPoint(transform.position));
    }

    protected virtual void OnSpawned(EnemySpawnContext context) { }
    protected virtual void OnDamaged(int damage, Vector2 hitDirection, Vector2 hitPoint) { }
    protected virtual void OnDied(Vector2 hitDirection) { }
}
