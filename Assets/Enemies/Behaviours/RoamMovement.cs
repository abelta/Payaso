using UnityEngine;

public class RoamMovement : MonoBehaviour, IEnemyMovement
{
    [Tooltip("0 uses the EnemyDefinition move speed.")]
    [SerializeField] private float speedOverride = 0f;
    [SerializeField] private bool startMovingRight = true;
    [SerializeField] private bool faceTarget = true;
    [SerializeField] private float facingDeadzone = 0.05f;

    private float direction = 1f;

    public void ResetMovement(EnemyBase enemy)
    {
        direction = startMovingRight ? 1f : -1f;
    }

    public void Tick(EnemyBase enemy, float deltaTime)
    {
        float speed = speedOverride > 0f
            ? speedOverride
            : (enemy.Definition != null ? enemy.Definition.MoveSpeed : 2f);

        if (EnemyBase.TryGetSideBounds(out float minX, out float maxX))
        {
            float halfWidth = enemy.HalfWidth;
            float x = enemy.Position.x;
            if (x - halfWidth <= minX + 0.001f)
            {
                direction = 1f;
            }
            else if (x + halfWidth >= maxX - 0.001f)
            {
                direction = -1f;
            }
        }

        enemy.DesiredVelocity = new Vector2(direction * speed, 0f);

        if (faceTarget && enemy.Target != null)
        {
            float dx = enemy.Target.position.x - enemy.Position.x;
            if (Mathf.Abs(dx) > facingDeadzone)
            {
                enemy.SetFacingOverride(dx);
            }
        }
    }
}
