using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum Difficulty
{
    // 나중에는 슬더스 마냥 스택으로 할 수도 있음
    Easy,
    Normal,
    Hard,
}

[Serializable]
public class DifficultyBudget
{
    public Difficulty Difficulty;
    public List<int> FloorBudgets = new();
    [Min(0)] public int BossBudget;
}

[CreateAssetMenu(fileName = "MapData", menuName = "Data/MapData")]
public class MapData : ScriptableObject
{
    [Header("난이도별 예산")]
    [SerializeField]
    private List<DifficultyBudget> difficultyBudgets = new();

    [field: Header("방 등장 시작 층")]
    [field: SerializeField, Min(2)]
    public int EliteStartFloor { get; private set; } = 5;

    [field: SerializeField, Min(2)]
    public int RestStartFloor { get; private set; } = 5;

    [field: Header("방 등장 가중치")]
    [field: SerializeField, Min(1)]
    public int BattleWeight { get; private set; } = 60;

    [field: SerializeField, Min(0)]
    public int EliteWeight { get; private set; } = 20;

    [field: SerializeField, Min(0)]
    public int RestWeight { get; private set; } = 20;

    [field: Header("엘리트 예산 배율")]
    [field: SerializeField, Min(1f)]
    public float EliteBudgetMultiplier { get; private set; } = 1.5f;

    public DifficultyBudget GetDifficultyBudget(Difficulty difficulty)
    {
        foreach (var budget in difficultyBudgets)
        {
            if (budget.Difficulty == difficulty)
            {
                return budget;
            }
        }

        throw new InvalidOperationException($"{difficulty} 난이도의 예산 데이터가 없습니다.");
    }
}
