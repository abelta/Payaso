using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invulnerabilityDuration = 0.75f;

    private float invulnerabilityRemaining;

    public float Max => maxHealth;
    public float Current { get; private set; }
    public bool IsDead => Current <= 0f;
    public bool IsInvulnerable => invulnerabilityRemaining > 0f;

    public event Action<float, float> HealthChanged;
    public event Action<Vector2> Damaged;
    public event Action Died;

    private void Awake()
    {
        Current = maxHealth;
        invulnerabilityRemaining = 0f;
    }

    private void Update()
    {
        if (invulnerabilityRemaining > 0f)
        {
            invulnerabilityRemaining -= Time.deltaTime;
        }
    }

    public void TakeHit(int damage, Vector2 hitDirection, Vector2 hitPoint)
    {
        if (IsDead || IsInvulnerable || damage <= 0) return;

        Current = Mathf.Max(Current - damage, 0f);
        invulnerabilityRemaining = Mathf.Max(0f, invulnerabilityDuration);

        HealthChanged?.Invoke(Current, maxHealth);
        Damaged?.Invoke(hitDirection);

        if (IsDead)
        {
            Died?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        Current = Mathf.Min(Current + amount, maxHealth);
        HealthChanged?.Invoke(Current, maxHealth);
    }
}
