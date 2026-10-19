using System;
using UnityEngine;

public class BattleSystem : Singleton<BattleSystem>
{
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private Player player;
    private HealthComponent _playerHealth;

    public event Action OnBattleEnd;
    public event Action OnVictory;
    public event Action OnDefeat;
    public bool IsBattleOver { get; private set; }
    
    public RoomGrade CurrentRoomGrade { get; private set; }

    void OnEnable()
    {
        if (enemyManager == null)
        {
            enemyManager = FindFirstObjectByType<EnemyManager>();
        }
        if (player == null)
        {
            player = FindFirstObjectByType<Player>();
        }
        if (enemyManager != null)
        {
            enemyManager.OnAllEnemiesDefeated += HandleBattleEnd;
        }
        _playerHealth = player != null ? player.GetComponent<HealthComponent>() : null;
        if (_playerHealth != null)
        {
            _playerHealth.OnDeath += HandleDefeat;
        }
    }

    public void BeginBattle()
    {
        IsBattleOver = false;
    }

    void HandleBattleEnd() => FinishBattle(true);
    void HandleDefeat() => FinishBattle(false);

    void FinishBattle(bool victory)
    {
        if (IsBattleOver)
        {
            return;
        }
        IsBattleOver = true;
        Debug.Log(victory ? "전투 승리" : "전투 패배");
        OnBattleEnd?.Invoke();
        if (victory)
        {
            OnVictory?.Invoke();
        }
        else
        {
            OnDefeat?.Invoke();
        }
    }

    void OnDisable()
    {
        if (enemyManager != null)
        {
            enemyManager.OnAllEnemiesDefeated -= HandleBattleEnd;
        }
        if (_playerHealth != null)
        {
            _playerHealth.OnDeath -= HandleDefeat;
        }
    }
}
