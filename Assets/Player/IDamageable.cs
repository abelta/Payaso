using UnityEngine;

public interface IDamageable
{
    void TakeHit(int damage, Vector2 hitDirection, Vector2 hitPoint);
}
