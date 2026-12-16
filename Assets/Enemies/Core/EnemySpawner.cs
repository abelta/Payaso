using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyPool))]
public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    public class SpawnEntry
    {
        [SerializeField] private EnemyDefinition definition;
        [SerializeField] private float weight = 1f;

        public EnemyDefinition Definition => definition;
        public float Weight => weight;
    }

    [SerializeField] private List<SpawnEntry> entries = new List<SpawnEntry>();
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float firstSpawnDelay = 1f;
    [SerializeField] private Transform target;

    private EnemyPool pool;
    private float timer;

    private void Awake()
    {
        pool = GetComponent<EnemyPool>();
    }

    private void Start()
    {
        timer = firstSpawnDelay;

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
    }

    private void Update()
    {
        if (entries == null || entries.Count == 0) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = spawnInterval;
        SpawnRandom();
    }

    private void SpawnRandom()
    {
        EnemyDefinition definition = PickDefinition();
        if (definition == null || definition.Prefab == null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        float cameraBottom = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y;
        float cameraTop = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y;

        float minX;
        float maxX;
        if (LevelBoundaries.Instance != null)
        {
            minX = LevelBoundaries.Instance.MinX;
            maxX = LevelBoundaries.Instance.MaxX;
        }
        else
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            minX = cam.transform.position.x - halfWidth;
            maxX = cam.transform.position.x + halfWidth;
        }

        float x = UnityEngine.Random.Range(minX, maxX);
        float y = definition.SpawnFromTop
            ? cameraTop + definition.SpawnMargin
            : cameraBottom - definition.SpawnMargin;

        EnemySpawnContext context = new EnemySpawnContext(new Vector2(x, y), Vector2.zero, target);
        pool.Spawn(definition, context);
    }

    private EnemyDefinition PickDefinition()
    {
        float totalWeight = 0f;
        foreach (SpawnEntry entry in entries)
        {
            if (entry != null && entry.Definition != null && entry.Weight > 0f)
            {
                totalWeight += entry.Weight;
            }
        }

        if (totalWeight <= 0f) return null;

        float roll = UnityEngine.Random.value * totalWeight;
        foreach (SpawnEntry entry in entries)
        {
            if (entry == null || entry.Definition == null || entry.Weight <= 0f) continue;

            roll -= entry.Weight;
            if (roll <= 0f) return entry.Definition;
        }

        return null;
    }
}
