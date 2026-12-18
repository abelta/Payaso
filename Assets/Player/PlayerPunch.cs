using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerPunch : MonoBehaviour
{
    [SerializeField] private int punchDamage = 10;
    [SerializeField] private float punchReach = 0.80f;
    [SerializeField] private Vector2 punchSize = new Vector2(1.2f, 1.2f);
    [SerializeField] private LayerMask enemyMask;

    private PlayerController playerController;
    private readonly HashSet<Collider2D> hitColliders = new HashSet<Collider2D>();
    private readonly HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        playerController.AttackPerformed += OnAttackPerformed;
    }

    private void OnDisable()
    {
        playerController.AttackPerformed -= OnAttackPerformed;
    }

    private void OnAttackPerformed(Vector2 facing)
    {
        Vector2 facingDir = facing.sqrMagnitude > 0.01f ? facing.normalized : Vector2.down;
        Vector2 center = (Vector2)transform.position + facingDir * punchReach;

        Collider2D[] results = Physics2D.OverlapBoxAll(center, punchSize, 0f, enemyMask);

        hitColliders.Clear();
        hitTargets.Clear();

        foreach (Collider2D col in results)
        {
            if (col == null || !hitColliders.Add(col)) continue;

            IDamageable damageable = col.GetComponentInParent<IDamageable>();
            if (damageable == null || !hitTargets.Add(damageable)) continue;

            Vector2 hitPoint = col.ClosestPoint(center);
            damageable.TakeHit(punchDamage, facingDir, hitPoint);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (playerController == null) playerController = GetComponent<PlayerController>();

        Vector2 facingDir = playerController != null ? playerController.FacingDirection : Vector2.down;
        Vector2 center = (Vector2)transform.position + facingDir * punchReach;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, punchSize);
    }
}
