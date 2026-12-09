using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PowerUpPickup : MonoBehaviour
{
    [SerializeField] private PowerUpEffect effect; // Just one single effect

    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float timer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetupVisuals();
    }

    public void Initialize(PowerUpEffect effect)
    {
        this.effect = effect;
        SetupVisuals();
    }

    private void SetupVisuals()
    {
        if (effect == null) return;

        currentFrame = 0;
        timer = 0f;

        if (effect.animationFrames != null && effect.animationFrames.Length > 0)
        {
            spriteRenderer.sprite = effect.animationFrames[0];
        }
    }

    private void Update()
    {
        if (effect == null || effect.animationFrames == null || effect.animationFrames.Length <= 1)
            return;

        timer += Time.deltaTime;
        float frameDuration = 1f / effect.framesPerSecond;

        if (timer >= frameDuration)
        {
            timer -= frameDuration;
            currentFrame = (currentFrame + 1) % effect.animationFrames.Length;
            spriteRenderer.sprite = effect.animationFrames[currentFrame];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (effect != null)
        {
            effect.Apply(other.gameObject);
        }

        Destroy(gameObject);
    }
}
