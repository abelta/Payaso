using UnityEngine;

[CreateAssetMenu(fileName = "NewScriptableObjectScript", menuName = "Scriptable Objects/NewScriptableObjectScript")]
public abstract class NewScriptableObjectScript : ScriptableObject
{
    public string name;
    public Sprite animationFrames;
    public float fps = 10f;
    
    public abstract void Apply(GameObject target);
}
