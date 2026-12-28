using System;
using System.Collections.Generic;

public enum SavePoint
{
    Map = 0,
    Battle = 1,
    Reward = 2
}

[Serializable]
public sealed class RunSaveData
{
    // Save
    public int SaveVersion = Constants.Save.Version;
    public int Revision;
    public string RunId;
    public SavePoint SavePoint;

    // Map
    public int Seed;
    public uint MapId;
    public Difficulty Difficulty;
    public int CurrentRoomId;
    public List<int> VisitedRooms = new();

    // Player
    public PlayerSaveData Player = new();

    // Reward
    public uint RewardBulletId;
    public int RewardBulletPrice;

    public List<uint> RewardModuleIds = new();
}
