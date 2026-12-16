using UnityEngine;

public class HomingMovement : MonoBehaviour, IEnemyMovement
{
    [Tooltip("0 uses the EnemyDefinition move speed.")]
    [SerializeField] private float speedOverride = 0f;
    [Tooltip("Turn rate in degrees per second.")]
    [SerializeField] private float turnSpeed = 180f;
    [SerializeField] private Vector2 initialDirection = Vector2.up;

    private Vector2 currentDirection;

    public void ResetMovement(EnemyBase enemy)
    {
        currentDirection = initialDirection.sqrMagnitude > 0.0001f
            ? initialDirection.normalized
            : Vector2.up;
    }

    public void Tick(EnemyBase enemy, float deltaTime)
    {
        if (enemy.Target != null)
        {
            Vector2 toTarget = enemy.Target.position - (Vector3)enemy.Position;
            if (toTarget.sqrMagnitude > 0.0001f)
            {
                Vector2 desiredDirection = toTarget.normalized;
                float currentAngle = Mathf.Atan2(currentDirection.y, currentDirection.x) * Mathf.Rad2Deg;
                float targetAngle = Mathf.Atan2(desiredDirection.y, desiredDirection.x) * Mathf.Rad2Deg;

                float nextAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, turnSpeed * deltaTime) * Mathf.Deg2Rad;
                currentDirection = new Vector2(Mathf.Cos(nextAngle), Mathf.Sin(nextAngle));
            }
        }

        float speed = speedOverride > 0f
            ? speedOverride
            : (enemy.Definition != null ? enemy.Definition.MoveSpeed : 2f);

        enemy.DesiredVelocity = currentDirection * speed;
    }
}
