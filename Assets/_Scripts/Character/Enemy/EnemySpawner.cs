using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // 범위 내에 무작위로 스폰
    
    // 타입에 따라 근접이면 +, 원거리면 -로 하기

    [SerializeField] private SpawnArea spawnArea;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float checkRadius = 0.5f;
    [SerializeField] private int maxTryCount = 10;

    [SerializeField] private Enemy enemyPrefab;
    
    [SerializeField] private Vector2 areaSize = Vector2.one;

    public bool TryGetSpawnPosition(out Vector3 result)
    {
        Bounds bounds = spawnArea.bounds;

        for (int i = 0; i < maxTryCount; i++)
        {
            Vector3 point = new Vector3(Random.Range(bounds.min.x, bounds.max.x), 0, 0);

            if (!spawnArea.OverlapPoint(point))
            {
                continue;
            }

            if (Physics2D.OverlapCircle(point, checkRadius, obstacleLayer))
            {
                continue;
            }
            
            result = point;
            return true;
        }
        
        result = Vector2.zero;
        return false;
    }

    public void Spawn(EnemyManager enemies)
    {
        ExpandArea(areaSize);
        for (int i = 0; i < maxTryCount; i++)
        {
            if (TryGetSpawnPosition(out Vector3 spawnPosition))
            {
                spawnPosition.y = spawnArea.bounds.min.y;
                enemies.Spawn(enemyPrefab, spawnPosition);
            }
            else
            {
                Debug.Log($"Spawn position {spawnPosition} does not exist");
            }
        }
    }

	public void ExpandArea(Vector2 direction)
	{
		spawnArea.GrowArea(direction);
	}
}
