using UnityEngine;

public class BGItem : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] float destroyMargin = 0.5f;
    [SerializeField] GameObject prefab;

    private float x;
    private SpriteRenderer spriteRenderer;
    private Camera cam;

    void Start()
    {
        GameObject visual = Instantiate(prefab, transform);
        spriteRenderer = visual.GetComponentInChildren<SpriteRenderer>();
        x = transform.position.x;
        cam = Camera.main;
    }

    public void Initialize(GameObject prefab)
    {
        this.prefab = prefab;
    }
    
    void Update()
    {
        transform.position = new Vector3(x, transform.position.y + Time.deltaTime * speed, transform.position.z);
        DestroyIfAboveCamera();
    }

    private void DestroyIfAboveCamera()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        float cameraTop = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y;
        float topEdge = spriteRenderer != null
            ? spriteRenderer.bounds.min.y
            : transform.position.y;

        if (topEdge > cameraTop + destroyMargin)
        {
            Destroy(gameObject);
        }
    }
}
