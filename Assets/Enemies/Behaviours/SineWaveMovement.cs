using UnityEngine;

public class SineWaveMovement : MonoBehaviour, IEnemyMovement
{
    [SerializeField] private Vector2 baseDirection = Vector2.up;
    [Tooltip("0 uses the EnemyDefinition move speed.")]
    [SerializeField] private float speedOverride = 0f;
    [SerializeField] private float amplitude = 1f;
    [SerializeField] private float frequency = 1f;

    private float elapsed;

    public void ResetMovement(EnemyBase enemy)
    {
        elapsed = 0f;
    }

    public void Tick(EnemyBase enemy, float deltaTime)
    {
        elapsed += deltaTime;

        float speed = speedOverride > 0f
            ? speedOverride
            : (enemy.Definition != null ? enemy.Definition.MoveSpeed : 2f);

        Vector2 dir = baseDirection.sqrMagnitude > 0.0001f ? baseDirection.normalized : Vector2.up;
        Vector2 perpendicular = new Vector2(-dir.y, dir.x);

        float angularFrequency = frequency * Mathf.PI * 2f;
        float lateralVelocity = Mathf.Cos(elapsed * angularFrequency) * amplitude * angularFrequency;

        enemy.DesiredVelocity = dir * speed + perpendicular * lateralVelocity;
    }
}
