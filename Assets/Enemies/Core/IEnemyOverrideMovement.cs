using UnityEngine;

public interface IEnemyOverrideMovement
{
    void ResetMovement(EnemyBase enemy);
    void Interrupt(EnemyBase enemy);
    bool TickOverride(EnemyBase enemy, float deltaTime, out Vector2 velocity);
}
