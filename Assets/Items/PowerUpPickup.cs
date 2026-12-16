using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PowerUpPickup : MonoBehaviour
{
    [SerializeField] private PowerUpEffect effect; // Just one single effect
    [SerializeField] private float fallSpeed = 1.5f;
    [SerializeField] private float destroyMargin = 0.5f;
    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float timer;

    private Rigidbody2D rigidbody2D;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetupVisuals();
        this.rigidbody2D = GetComponent<Rigidbody2D>();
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
        UpdateAnimation();
        DestroyIfBelowCamera();
    }

    private void UpdateAnimation()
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

    private void DestroyIfBelowCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float cameraBottom = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y;
        if (spriteRenderer.bounds.max.y < cameraBottom - destroyMargin)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        this.rigidbody2D.linearVelocity = Vector2.down * fallSpeed;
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
