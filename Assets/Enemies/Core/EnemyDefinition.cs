using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDefinition", menuName = "Game/Enemy Definition")]
public class EnemyDefinition : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string displayName = "Enemy";
    [SerializeField] private GameObject prefab;

    [Header("Stats")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private int scoreValue = 10;

    [Header("On Hit")]
    [SerializeField] private float punchRicochetSpeed = 8f;
    [SerializeField] private float ricochetStunDuration = 0.5f;

    [Header("Spawning")]
    [SerializeField] private bool spawnFromTop = false;
    [SerializeField] private float spawnMargin = 1f;

    [Header("Pooling")]
    [SerializeField] private int poolCapacity = 8;
    [SerializeField] private int poolMaxSize = 32;

    public string DisplayName => displayName;
    public EnemyBase Prefab => prefab != null ? prefab.GetComponent<EnemyBase>() : null;
    public int MaxHealth => maxHealth;
    public float MoveSpeed => moveSpeed;
    public int ContactDamage => contactDamage;
    public int ScoreValue => scoreValue;
    public float PunchRicochetSpeed => punchRicochetSpeed;
    public float RicochetStunDuration => ricochetStunDuration;
    public bool SpawnFromTop => spawnFromTop;
    public float SpawnMargin => spawnMargin;
    public int PoolCapacity => poolCapacity;
    public int PoolMaxSize => poolMaxSize;
}
