using System;
using UnityEngine;
using Random = System.Random;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private SpawnArea spawnArea;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float checkRadius = 0.5f;
    [SerializeField] private int maxTryCount = 10;

    [SerializeField] private Vector2 areaSize = Vector2.one;

    public void Spawn(Wave wave, EnemyManager enemies, int seed)
    {
        var random = new Random(seed);
        ExpandArea(areaSize);

        foreach (var info in wave.Enemies)
        {
            if (!TryGetSpawnPosition(random, out var position))
            {
                throw new InvalidOperationException($"{info.Data.name}의 생성 위치를 찾지 못했습니다.");
            }

            enemies.Spawn(info, position);
        }
    }

    private bool TryGetSpawnPosition(Random random, out Vector3 result)
    {
        Bounds bounds = spawnArea.bounds;

        for (int i = 0; i < maxTryCount; i++)
        {
            float x = Mathf.Lerp(bounds.min.x, bounds.max.x, (float)random.NextDouble());
            Vector3 point = new Vector3(x, bounds.min.y, 0f);

            if (!spawnArea.OverlapPoint(point))
            {
                continue;
            }

            // 발 위치를 기준으로 검사 원이 바닥과 겹치지 않도록 한다.
            Vector2 center = (Vector2)point + Vector2.up * checkRadius;
            if (Physics2D.OverlapCircle(center, checkRadius, obstacleLayer))
            {
                continue;
            }
            
            result = point;
            return true;
        }
        
        result = Vector3.zero;
        return false;
    }

    public void ExpandArea(Vector2 direction)
    {
        spawnArea.GrowArea(direction);
    }
}
