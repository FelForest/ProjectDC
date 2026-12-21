using UnityEngine;

[RequireComponent(typeof(PoolManager))]
public sealed class EnemyCreator : MonoBehaviour
{
    private PoolManager poolManager;

    private void Awake()
    {
        poolManager = GetComponent<PoolManager>();
    }

    public Enemy Create(EnemySpawnInfo info, Vector3 position)
    {
        var prefab = info.Data.Prefab;
        if (!poolManager.TryGet(prefab, out var enemy))
        {
            enemy = Instantiate(prefab, poolManager.PoolRoot, false);
            enemy.gameObject.SetActive(false);
            poolManager.Register(prefab, enemy);
        }

        enemy.transform.SetParent(null, false);
        enemy.transform.SetPositionAndRotation(position, prefab.transform.rotation);
        enemy.Setup(info);
        enemy.gameObject.SetActive(true);
        return enemy;
    }
}
