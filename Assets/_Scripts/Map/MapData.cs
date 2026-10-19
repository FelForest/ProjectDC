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
}


[CreateAssetMenu(fileName = "MapData", menuName = "Data/MapData")]

// 난이도, 층별로 예산 저장해 놓기 위한거
public class MapData : ScriptableObject
{
    //enum 키로 가지고 값을 리스트로 가지는거 만들면 될듯
    [SerializeField]
    private List<DifficultyBudget> difficultyBudgets = new();

    public bool GetBudgets(Difficulty difficulty, out List<int> budgets)
    {
        foreach (var budget in difficultyBudgets)
        {
            if (budget.Difficulty == difficulty)
            {
                budgets = budget.FloorBudgets;
                return true;
            }
        }
        
        budgets = new List<int>();
        return false;
    }
}
