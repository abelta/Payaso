using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ManagerItemsDrop : MonoBehaviour
{
    private Vector2 direction;
    private float maxX;
    private float minX;
    private float maxY;
    private Rigidbody2D rigidBody;
    private float lastDroped;

    [SerializeField] private float speed = 5f;
    [SerializeField] private float dropSpeed = 0.5f;
    [SerializeField] private PowerUpPickup powerUpPickup;
    [SerializeField] private PowerUpEffect[] availableEffects;

    void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        lastDroped = 0;
    }

    void Start()
    {
        // Set initial position.
        minX = LevelBoundaries.Instance.MinX;
        maxX = LevelBoundaries.Instance.MaxX;
        maxY = LevelBoundaries.Instance.MaxY;
        transform.position = new Vector3((minX + maxX) / 2, maxY, transform.position.z);
        direction = Vector2.right;
    }

    void Update()
    {
        // Control direction and movement.
        if (transform.position.x >= maxX) direction = Vector2.left;
        if (transform.position.x <= minX) direction = Vector2.right;
        
        rigidBody.linearVelocity = direction * speed;

        // Control item drop.
        lastDroped += Time.deltaTime;
        if (lastDroped >= dropSpeed) {
            lastDroped = 0;
            int randomIndex = Random.Range(0, availableEffects.Length);
            PowerUpPickup pickup = Instantiate(powerUpPickup, transform.position, Quaternion.identity);
            pickup.Initialize(availableEffects[randomIndex]);
        }
    }
}
