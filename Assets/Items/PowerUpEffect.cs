using UnityEngine;

public abstract class PowerUpEffect : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private AnimationClip animationClip;

    public string DisplayName => displayName;
    public AnimationClip AnimationClip => animationClip;

    public abstract void Apply(GameObject target);
}
