using UnityEngine;

public class StraightFallMovement : MonoBehaviour, IEnemyMovement
{
    [SerializeField] private Vector2 direction = Vector2.up;
    [Tooltip("0 uses the EnemyDefinition move speed.")]
    [SerializeField] private float speedOverride = 0f;

    public void ResetMovement(EnemyBase enemy) { }

    public void Tick(EnemyBase enemy, float deltaTime)
    {
        float speed = speedOverride > 0f
            ? speedOverride
            : (enemy.Definition != null ? enemy.Definition.MoveSpeed : 2f);

        Vector2 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.up;
        enemy.DesiredVelocity = dir * speed;
    }
}
