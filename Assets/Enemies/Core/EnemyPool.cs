using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    private readonly Dictionary<EnemyDefinition, ObjectPool<EnemyBase>> pools =
        new Dictionary<EnemyDefinition, ObjectPool<EnemyBase>>();

    public EnemyBase Spawn(EnemyDefinition definition, EnemySpawnContext context)
    {
        if (definition == null || definition.Prefab == null) return null;

        if (!pools.TryGetValue(definition, out ObjectPool<EnemyBase> pool))
        {
            pool = CreatePool(definition);
            pools.Add(definition, pool);
        }

        EnemyBase enemy = pool.Get();
        enemy.Spawn(context);
        return enemy;
    }

    private ObjectPool<EnemyBase> CreatePool(EnemyDefinition definition)
    {
        ObjectPool<EnemyBase> pool = null;

        pool = new ObjectPool<EnemyBase>(
            createFunc: () =>
            {
                EnemyBase enemy = Instantiate(definition.Prefab, transform);
                enemy.Configure(definition);
                enemy.SetReleaseCallback(e => pool.Release(e));
                return enemy;
            },
            actionOnGet: enemy =>
            {
                enemy.transform.SetParent(null, true);
                enemy.gameObject.SetActive(true);
            },
            actionOnRelease: enemy =>
            {
                enemy.transform.SetParent(transform, false);
                enemy.gameObject.SetActive(false);
            },
            actionOnDestroy: enemy =>
            {
                if (enemy != null) Destroy(enemy.gameObject);
            },
            collectionCheck: false,
            defaultCapacity: Mathf.Max(1, definition.PoolCapacity),
            maxSize: Mathf.Max(1, definition.PoolMaxSize));

        return pool;
    }
}
