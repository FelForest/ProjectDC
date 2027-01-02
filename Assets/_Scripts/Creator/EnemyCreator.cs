using UnityEngine;

public sealed class EnemyCreator : MonoBehaviour
{
    public Enemy Create(EnemySpawnInfo info, Vector3 position)
    {
        var poolManager = PoolManager.Instance;
        var prefab = info.Data.Prefab;
        if (!poolManager.TryGet(prefab, out var enemy))
        {
            enemy = Instantiate(prefab, poolManager.PoolRoot, false);
            enemy.gameObject.SetActive(false);
            poolManager.Register(prefab, enemy);
        }

        try
        {
            enemy.transform.SetParent(null, false);
            enemy.transform.SetPositionAndRotation(position, prefab.transform.rotation);
            enemy.Setup(info);
            enemy.gameObject.SetActive(true);
            return enemy;
        }
        catch
        {
            // 초기화 도중 실패한 인스턴스는 다음 대여에 사용하지 않는다.
            poolManager.Unregister(enemy);
            Destroy(enemy.gameObject);
            throw;
        }
    }
}
