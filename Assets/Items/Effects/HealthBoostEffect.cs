using UnityEngine;

[CreateAssetMenu(fileName = "HealthBoostEffect", menuName = "Game/PowerUp Effect/Health Boost")]
public class HealthBoostEffect : PowerUpEffect
{
    public float healAmount = 10f;

    public override void Apply(GameObject target)
    {
        var health = target.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.Heal(healAmount);
        }
    }
}
