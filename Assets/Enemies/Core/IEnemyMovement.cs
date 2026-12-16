public interface IEnemyMovement
{
    void ResetMovement(EnemyBase enemy);
    void Tick(EnemyBase enemy, float deltaTime);
}
