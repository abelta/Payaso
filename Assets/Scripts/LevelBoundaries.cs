using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class LevelBoundaries : MonoBehaviour
{
    public static LevelBoundaries Instance { get; private set; }

    [Header("Screen Percentage Margins (0 to 0.45)")]
    [Range(0f, 0.45f)]
    [SerializeField] private float horizontalMarginPercent = 0.20f; // 20% left & right
    [Range(0f, 0.45f)]
    [SerializeField] private float verticalMarginPercent = 0.0f;    // 0% top & bottom (full height)

    [Header("Wall Settings")]
    [SerializeField] private float wallThickness = 2f;

    private BoxCollider2D areaCollider;

    // Exact world-space edges of your playable area
    public float MinX => areaCollider.bounds.min.x;
    public float MaxX => areaCollider.bounds.max.x;
    public float MinY => areaCollider.bounds.min.y;
    public float MaxY => areaCollider.bounds.max.y;

    void Awake()
    {
        Instance = this;
        areaCollider = GetComponent<BoxCollider2D>();
        areaCollider.isTrigger = true;

        FitToCamera();
        BuildSolidWalls();

        Debug.Log($"MinX: {MinX}");
        Debug.Log($"MaxX: {MaxX}");
        Debug.Log($"MinY: {MinY}");
        Debug.Log($"MaxY: {MaxY}");
    }

    private void FitToCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("LevelBounds: No Main Camera found in the scene!");
            return;
        }

        // Center the LevelBounds object on the camera's X and Y
        transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
        areaCollider.offset = Vector2.zero;

        // Calculate full camera dimensions in world units
        float fullHeight = cam.orthographicSize * 2f;
        float fullWidth = fullHeight * cam.aspect;

        // Subtract both left/right (or top/bottom) margins from the total size
        float playableWidth = fullWidth * (1f - (horizontalMarginPercent * 2f));
        float playableHeight = fullHeight * (1f - (verticalMarginPercent * 2f));

        areaCollider.size = new Vector2(playableWidth, playableHeight);
    }

    private void BuildSolidWalls()
    {
        Bounds b = areaCollider.bounds;
        float width = b.size.x;
        float height = b.size.y;
        float halfThick = wallThickness / 2f;

        // Top & Bottom Walls
        CreateWall("TopWall", new Vector2(b.center.x, b.max.y + halfThick), new Vector2(width + wallThickness * 2, wallThickness));
        CreateWall("BottomWall", new Vector2(b.center.x, b.min.y - halfThick), new Vector2(width + wallThickness * 2, wallThickness));

        // Left & Right Walls
        CreateWall("LeftWall", new Vector2(b.min.x - halfThick, b.center.y), new Vector2(wallThickness, height));
        CreateWall("RightWall", new Vector2(b.max.x + halfThick, b.center.y), new Vector2(wallThickness, height));
    }

    private void CreateWall(string wallName, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.parent = transform;
        wall.transform.position = position;
        wall.layer = gameObject.layer;

        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    public Vector2 GetRandomPointInside(float padding = 0f)
    {
        float x = Random.Range(MinX + padding, MaxX - padding);
        float y = Random.Range(MinY + padding, MaxY - padding);
        return new Vector2(x, y);
    }
}
