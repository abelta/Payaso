using UnityEngine;
using UnityEngine.Pool;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private float minFireInterval = 0.75f;
    [SerializeField] private float maxFireInterval = 2f;
    [SerializeField] private float firstShotDelay = 0.5f;
    [SerializeField] private float shootAnimationDuration = 0.25f;
    [SerializeField] private float projectileSpeed = 4f;
    [SerializeField] private int damage = 1;
    [SerializeField] private bool aimAtTarget = true;
    [SerializeField] private Vector2 fireDirection = Vector2.down;

    private EnemyBase enemy;
    private ObjectPool<EnemyProjectile> projectilePool;
    private float timer;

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
        timer = firstShotDelay;
    }

    private void Update()
    {
        if (enemy == null || !enemy.IsAlive || projectilePrefab == null) return;
        if (enemy.State != EnemyState.Active && enemy.State != EnemyState.Shooting) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = NextFireInterval();
        enemy.TriggerShootingAnimation(shootAnimationDuration);
        Fire();
    }

    private float NextFireInterval()
    {
        float min = Mathf.Max(0.01f, Mathf.Min(minFireInterval, maxFireInterval));
        float max = Mathf.Max(min, Mathf.Max(minFireInterval, maxFireInterval));
        return Random.Range(min, max);
    }

    private void Fire()
    {
        EnsurePool();

        Vector2 origin = muzzle != null ? (Vector2)muzzle.position : enemy.Position;
        Vector2 direction = fireDirection.sqrMagnitude > 0.0001f ? fireDirection.normalized : Vector2.down;

        if (aimAtTarget && enemy.Target != null)
        {
            Vector2 toTarget = (Vector2)enemy.Target.position - origin;
            if (toTarget.sqrMagnitude > 0.0001f) direction = toTarget.normalized;
        }

        EnemyProjectile projectile = projectilePool.Get();
        projectile.Launch(origin, direction * projectileSpeed, damage);
    }

    private void EnsurePool()
    {
        if (projectilePool != null) return;

        projectilePool = new ObjectPool<EnemyProjectile>(
            createFunc: () =>
            {
                EnemyProjectile projectile = Instantiate(projectilePrefab, transform.parent);
                projectile.SetReleaseCallback(p => projectilePool.Release(p));
                return projectile;
            },
            actionOnGet: projectile => projectile.gameObject.SetActive(true),
            actionOnRelease: projectile => projectile.gameObject.SetActive(false),
            actionOnDestroy: projectile =>
            {
                if (projectile != null) Destroy(projectile.gameObject);
            },
            collectionCheck: false,
            defaultCapacity: 8,
            maxSize: 32);
    }
}
