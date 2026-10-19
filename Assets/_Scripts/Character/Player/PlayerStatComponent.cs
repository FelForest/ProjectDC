using System.Collections.Generic;
using UnityEngine;

public class PlayerStatComponent : StatComponent
{
    public int DrawCount { get; private set; }
    public int MaxDrawCount { get; private set; }
    
    public List<BulletData> Bullets { get; private set; }

    public override void Setup()
    {
        base.Setup();
        PlayerData playerData = CharacterData as PlayerData;


        if (playerData != null)
        {
            DrawCount = playerData.DrawCount;
            MaxDrawCount = playerData.MaxDrawCount;
            Bullets = new List<BulletData>(playerData.Bullets);
        }
        else
        {
            Debug.Log("playerData is null");
        }
    }

    public bool TryGetPlayerData(out PlayerData  playerData)
    {
        playerData = CharacterData as PlayerData;
        return playerData is not null;
    }
    
    public void SetDrawCount(int count)
    {
        DrawCount = count;
    }
}