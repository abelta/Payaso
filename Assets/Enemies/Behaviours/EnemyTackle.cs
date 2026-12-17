using UnityEngine;

public class EnemyTackle : MonoBehaviour, IEnemyOverrideMovement
{
    private enum TacklePhase
    {
        Idle,
        Windup,
        Dash,
        Cooldown
    }

    [Header("Trigger")]
    [SerializeField] private float tackleRange = 4f;
    [SerializeField] private float firstTackleDelay = 1f;
    [SerializeField] private float cooldown = 2f;

    [Header("Tackle")]
    [SerializeField] private float windupDuration = 0.35f;
    [SerializeField] private float tackleSpeed = 8f;
    [SerializeField] private float tackleDuration = 0.5f;
    [SerializeField] private bool aimAtTarget = true;
    [SerializeField] private Vector2 fallbackDirection = Vector2.up;

    private EnemyBase enemy;
    private TacklePhase phase = TacklePhase.Idle;
    private float phaseTimer;
    private Vector2 dashDirection;

    private void Awake()
    {
        enemy = GetComponent<EnemyBase>();
    }

    private void OnEnable()
    {
        if (enemy == null) enemy = GetComponent<EnemyBase>();
        if (enemy != null) enemy.Spawned += HandleSpawned;
    }

    private void OnDisable()
    {
        if (enemy != null) enemy.Spawned -= HandleSpawned;
    }

    private void HandleSpawned(EnemyBase spawnedEnemy)
    {
        ResetMovement(spawnedEnemy);
    }

    public void ResetMovement(EnemyBase owner)
    {
        phase = TacklePhase.Idle;
        phaseTimer = Mathf.Max(0f, firstTackleDelay);
        dashDirection = GetFallbackDirection();
    }

    public void Interrupt(EnemyBase owner)
    {
        if (phase != TacklePhase.Windup && phase != TacklePhase.Dash) return;

        EnterPhase(TacklePhase.Cooldown, cooldown);
    }

    public bool TickOverride(EnemyBase owner, float deltaTime, out Vector2 velocity)
    {
        velocity = Vector2.zero;
        if (owner == null || !owner.IsAlive) return false;

        switch (phase)
        {
            case TacklePhase.Idle:
                phaseTimer -= deltaTime;
                if (phaseTimer <= 0f && TryGetTargetDirection(owner, out Vector2 aimDirection))
                {
                    dashDirection = aimDirection;
                    if (windupDuration > 0f)
                    {
                        EnterPhase(TacklePhase.Windup, windupDuration);
                        return true;
                    }

                    StartDash();
                }
                return false;

            case TacklePhase.Windup:
                phaseTimer -= deltaTime;
                if (aimAtTarget && TryGetTargetDirection(owner, out Vector2 trackedDirection))
                {
                    dashDirection = trackedDirection;
                }

                if (phaseTimer <= 0f)
                {
                    StartDash();
                }
                return true;

            case TacklePhase.Dash:
                phaseTimer -= deltaTime;
                if (phaseTimer <= 0f)
                {
                    EnterPhase(TacklePhase.Cooldown, cooldown);
                    return false;
                }

                velocity = dashDirection * tackleSpeed;
                return true;

            case TacklePhase.Cooldown:
                phaseTimer -= deltaTime;
                if (phaseTimer <= 0f)
                {
                    phase = TacklePhase.Idle;
                    phaseTimer = 0f;
                }
                return false;
        }

        return false;
    }

    private void StartDash()
    {
        if (tackleDuration <= 0f)
        {
            EnterPhase(TacklePhase.Cooldown, cooldown);
            return;
        }

        EnterPhase(TacklePhase.Dash, tackleDuration);
    }

    private void EnterPhase(TacklePhase nextPhase, float duration)
    {
        phase = nextPhase;
        phaseTimer = Mathf.Max(0f, duration);
    }

    private bool TryGetTargetDirection(EnemyBase owner, out Vector2 direction)
    {
        if (aimAtTarget && owner.Target != null)
        {
            Vector2 toTarget = (Vector2)owner.Target.position - owner.Position;
            if (toTarget.sqrMagnitude <= tackleRange * tackleRange && toTarget.sqrMagnitude > 0.0001f)
            {
                direction = toTarget.normalized;
                return true;
            }

            direction = Vector2.zero;
            return false;
        }

        if (aimAtTarget)
        {
            direction = Vector2.zero;
            return false;
        }

        if (owner.Target != null && tackleRange > 0f)
        {
            float distanceSqr = ((Vector2)owner.Target.position - owner.Position).sqrMagnitude;
            if (distanceSqr > tackleRange * tackleRange)
            {
                direction = Vector2.zero;
                return false;
            }
        }

        direction = GetFallbackDirection();
        return true;
    }

    private Vector2 GetFallbackDirection()
    {
        return fallbackDirection.sqrMagnitude > 0.0001f
            ? fallbackDirection.normalized
            : Vector2.up;
    }
}
