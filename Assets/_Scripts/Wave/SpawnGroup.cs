using System.Collections.Generic;

public sealed class SpawnGroup
{
    public int SpawnTurn { get; }
    public IReadOnlyList<EnemySpawnInfo> Enemies { get; }

    public SpawnGroup(int spawnTurn, List<EnemySpawnInfo> enemies)
    {
        SpawnTurn = spawnTurn;
        Enemies = enemies.AsReadOnly();
    }
}
