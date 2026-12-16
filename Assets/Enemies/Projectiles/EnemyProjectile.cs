using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float despawnMargin = 1f;

    private Rigidbody2D rb;
    private Collider2D col;
    private Action<EnemyProjectile> releaseCallback;
    private int damage;
    private float lifeTimer;
    private bool released = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        col.isTrigger = true;
    }

    public void SetReleaseCallback(Action<EnemyProjectile> callback)
    {
        releaseCallback = callback;
    }

    public void Launch(Vector2 position, Vector2 velocity, int damageAmount)
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        released = false;
        damage = damageAmount;
        lifeTimer = lifetime;

        gameObject.SetActive(true);
        transform.position = position;
        rb.position = position;
        rb.linearVelocity = velocity;
    }

    private void Update()
    {
        if (released) return;

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Release();
            return;
        }

        Camera cam = Camera.main;
        if (cam == null) return;

        float cameraBottom = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y - despawnMargin;
        float cameraTop = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y + despawnMargin;
        float cameraLeft = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x - despawnMargin;
        float cameraRight = cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x + despawnMargin;

        Vector3 pos = transform.position;
        if (pos.y < cameraBottom || pos.y > cameraTop || pos.x < cameraLeft || pos.x > cameraRight)
        {
            Release();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (released || other == null) return;
        if (!other.CompareTag("Player") && !other.transform.root.CompareTag("Player")) return;

        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            Vector2 direction = rb != null ? rb.linearVelocity.normalized : Vector2.down;
            damageable.TakeHit(damage, direction, other.ClosestPoint(transform.position));
        }

        Release();
    }

    private void Release()
    {
        if (released) return;
        released = true;

        if (releaseCallback != null)
        {
            releaseCallback(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
