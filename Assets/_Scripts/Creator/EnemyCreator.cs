using UnityEngine;

[RequireComponent(typeof(PoolManager))]
public sealed class EnemyCreator : MonoBehaviour
{
    private PoolManager poolManager;

    private void Awake()
    {
        poolManager = GetComponent<PoolManager>();
    }

    public Enemy Create(EnemyData data, Vector3 position)
    {
        var prefab = data.Prefab;
        if (!poolManager.TryGet(prefab, out var enemy))
        {
            enemy = Instantiate(prefab, poolManager.PoolRoot, false);
            enemy.gameObject.SetActive(false);
            poolManager.Register(prefab, enemy);
        }

        enemy.transform.SetParent(null, false);
        enemy.transform.SetPositionAndRotation(position, prefab.transform.rotation);
        enemy.Setup(data.CharacterData);
        enemy.gameObject.SetActive(true);
        return enemy;
    }
}
