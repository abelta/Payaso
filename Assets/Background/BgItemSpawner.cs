using UnityEngine;

public class BgItemSpawner : MonoBehaviour
{

    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float spawnSpeed = 0.1f;
    [SerializeField] BGItem bgItemPrefab; // Holds BgItem.
    [SerializeField] GameObject[] bgItemPrefabs; // Holds possible images for the bgItem.

    private float lastSpawned = 0f;

    private float minX;
    private float maxX;
    private float PADDING = 1;

    private Vector2 direction = Vector2.right;

    private void FitToCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("LevelBounds: No Main Camera found in the scene!");
            return;
        }

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        minX = cam.transform.position.x - halfWidth;
        maxX = cam.transform.position.x + halfWidth;
        transform.position = new Vector3(minX, cam.transform.position.y - halfHeight - PADDING, transform.position.z);
    }
    
    void Start()
    {
        FitToCamera();
    }

    void Update()
    {
        if (direction == Vector2.right) {
            transform.position = new Vector3(transform.position.x + Time.deltaTime * moveSpeed, transform.position.y, transform.position.z);
            if (transform.position.x >= maxX) direction = Vector2.left;
        } else {
            transform.position = new Vector3(transform.position.x - Time.deltaTime * moveSpeed, transform.position.y, transform.position.z);
            if (transform.position.x <= minX) direction = Vector2.right;
        }

        lastSpawned += Time.deltaTime;
        if (lastSpawned >= spawnSpeed) {
            int randomIndex = Random.Range(0, bgItemPrefabs.Length);
            BGItem bgItem = Instantiate(bgItemPrefab, transform);
            bgItem.Initialize(bgItemPrefabs[randomIndex]);
            lastSpawned = 0;
        }
    }
}
