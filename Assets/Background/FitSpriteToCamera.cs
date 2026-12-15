using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FitSpriteToCamera : MonoBehaviour
{
    [Tooltip("If true, stretches the sprite to fill the screen. If false, keeps aspect ratio.")]
    public bool stretchToFill = true;

    void Start()
    {
        Resize();
    }

    public void Resize()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr.sprite == null || Camera.main == null) return;

        // Calculate camera dimensions in world units
        float worldScreenHeight = Camera.main.orthographicSize * 2f;
        float worldScreenWidth = worldScreenHeight * Camera.main.aspect;

        // Get sprite dimensions in world units (at scale 1,1,1)
        float spriteWidth = sr.sprite.bounds.size.x;
        float spriteHeight = sr.sprite.bounds.size.y;

        Vector3 newScale = transform.localScale;

        if (stretchToFill)
        {
            newScale.x = worldScreenWidth / spriteWidth;
            newScale.y = worldScreenHeight / spriteHeight;
        }
        else
        {
            // Scale uniformly to cover the entire screen without distortion
            float scale = Mathf.Max(worldScreenWidth / spriteWidth, worldScreenHeight / spriteHeight);
            newScale.x = scale;
            newScale.y = scale;
        }

        transform.localScale = newScale;
    }
}
