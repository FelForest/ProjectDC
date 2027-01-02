using System;
using Newtonsoft.Json;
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
    [JsonRequired]
    public int SaveVersion = Constants.Save.Version;
    [JsonRequired]
    public int Revision;
    [JsonRequired]
    public string RunId;
    [JsonRequired]
    public SavePoint SavePoint;

    // Map
    [JsonRequired]
    public int Seed;
    [JsonRequired]
    public uint MapId;
    [JsonRequired]
    public Difficulty Difficulty;
    [JsonRequired]
    public int CurrentRoomId;
    [JsonRequired]
    public List<int> VisitedRooms = new();

    // Player
    [JsonRequired]
    public PlayerSaveData Player = new();

    // Reward
    [JsonRequired]
    public uint RewardBulletId;
    [JsonRequired]
    public int RewardBulletPrice;

    [JsonRequired]
    public List<uint> RewardModuleIds = new();
}
