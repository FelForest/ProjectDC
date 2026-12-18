using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerManager : MonoBehaviour
{
    [field: SerializeField] public Player Player { get; private set; }

    public event Action<Player> OnPlayerDead;

    private void OnEnable()
    {
        if (Player != null)
        {
            Player.OnDeath += HandlePlayerDeath;
        }
    }

    private void OnDisable()
    {
        if (Player != null)
        {
            Player.OnDeath -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath(Player player)
    {
        OnPlayerDead?.Invoke(player);
    }
}
