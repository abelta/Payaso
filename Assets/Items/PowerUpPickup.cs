using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

[RequireComponent(typeof(SpriteRenderer))]
public class PowerUpPickup : MonoBehaviour
{
    [SerializeField] private PowerUpEffect effect; // Just one single effect
    [SerializeField] private float fallSpeed = 1.5f;
    [SerializeField] private float destroyMargin = 0.5f;
    private SpriteRenderer spriteRenderer;

    private Rigidbody2D rigidbody2D;

    private PlayableGraph playableGraph;
    private AnimationClipPlayable clipPlayable;
    private AnimationClip currentClip;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        SetupVisuals();
    }

    private void OnDestroy()
    {
        DestroyPlayableGraph();
    }

    public void Initialize(PowerUpEffect effect)
    {
        this.effect = effect;
        SetupVisuals();
    }

    private void SetupVisuals()
    {
        DestroyPlayableGraph();
        currentClip = effect != null ? effect.AnimationClip : null;
        if (currentClip == null || currentClip.length <= 0f) return;

        Animator animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = gameObject.AddComponent<Animator>();
        }

        playableGraph = PlayableGraph.Create($"PowerUpPickup_{name}");
        clipPlayable = AnimationClipPlayable.Create(playableGraph, currentClip);
        clipPlayable.SetApplyFootIK(false);
        clipPlayable.SetApplyPlayableIK(false);
        clipPlayable.SetTime(0d);

        AnimationPlayableOutput output = AnimationPlayableOutput.Create(playableGraph, "Clip", animator);
        output.SetSourcePlayable(clipPlayable);
        playableGraph.Play();
        playableGraph.Evaluate(0f);
    }

    private void DestroyPlayableGraph()
    {
        if (playableGraph.IsValid())
        {
            playableGraph.Destroy();
        }
    }

    private void Update()
    {
        LoopClip();
        DestroyIfBelowCamera();
    }

    private void LoopClip()
    {
        if (!playableGraph.IsValid() || currentClip == null || currentClip.length <= 0f) return;

        double time = clipPlayable.GetTime();
        if (time >= currentClip.length)
        {
            clipPlayable.SetTime(time % currentClip.length);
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
        rigidbody2D.linearVelocity = Vector2.down * fallSpeed;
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
