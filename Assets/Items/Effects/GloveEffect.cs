using UnityEngine;

[CreateAssetMenu(fileName = "GloveEffect", menuName = "Game/PowerUp Effect/Glove")]
public class GloveEffect : PowerUpEffect
{
    public override void Apply(GameObject target)
    {
        var player = target.GetComponent<PlayerController>();
        if (player != null)
        {
            player.ActivateGlove();
        }
    }
}
