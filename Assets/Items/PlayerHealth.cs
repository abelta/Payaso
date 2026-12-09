using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;

    public float Current { get; private set; }

    private void Awake()
    {
        Current = maxHealth;
    }

    public void Heal(float amount)
    {
        Current = Mathf.Min(Current + amount, maxHealth);
    }
}
