using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerManager : Singleton<PlayerManager>
{
    [field: SerializeField] public PlayerObject PlayerObject { get; private set; }

    [SerializeField] private PlayerData playerData;

    public Player Player { get; private set; }

    public override void Setup()
    {
        base.Setup();
        if (Instance != this || Player != null)
        {
            return;
        }

        CreatePlayer(playerData);
    }

    public void CreatePlayer(PlayerData data)
    {
        Player = new Player(data);
        PlayerObject.Setup(Player);
    }

    public event Action<PlayerObject> OnPlayerDead;

    private void OnEnable()
    {
        if (PlayerObject != null)
        {
            PlayerObject.OnDeath += HandlePlayerDeath;
        }
    }

    private void OnDisable()
    {
        if (PlayerObject != null)
        {
            PlayerObject.OnDeath -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath(PlayerObject player)
    {
        OnPlayerDead?.Invoke(player);
    }
}
