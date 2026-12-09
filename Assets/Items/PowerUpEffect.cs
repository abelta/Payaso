using UnityEngine;

public abstract class PowerUpEffect : ScriptableObject
{
    public string displayName;
    public Sprite[] animationFrames;
    public float framesPerSecond = 10f;
    
    public abstract void Apply(GameObject target);
}
