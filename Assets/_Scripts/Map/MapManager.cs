using UnityEngine;

public class MapManager : Singleton<MapManager>
{
    // 게임 시작시 맵 생성 하는 것

    public void GenerateMap(int seed, Difficulty difficulty)
    {
        System.Random random = new System.Random(seed);
    }
}
