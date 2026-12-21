using System;
using TMPro;
using UnityEngine;

// 씬에 남는 것은 UI와 배치 정보뿐이다. 전투 상태는 입장할 때마다 새로 만든다.
public sealed class BattleRoomView : MonoBehaviour
{
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private CartridgeBelt cartridgeBelt;
    [SerializeField] private TextMeshProUGUI turnText;
    [SerializeField] private EnemyCreator enemyCreator;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Enemy[] enemyTemplates;
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private RewardSystem rewards;

    public BattleManager CurrentBattle { get; private set; }
    private BattleRoom room;

    public void Open(BattleRoom battleRoom)
    {
        if (CurrentBattle != null)
        {
            throw new InvalidOperationException("이미 전투 중입니다.");
        }
        room = battleRoom;
        var battle = new BattleManager(playerManager, cartridgeBelt, enemyCreator);
        CurrentBattle = battle;
        battle.Turns.OnTurnChanged += ShowTurn;
        battle.OnVictory += Victory;
        battle.OnDefeat += room.HandleDefeat;

        if (spawner != null && spawner.isActiveAndEnabled)
        {
            spawner.Spawn(battle.Enemies);
        }
        else if (enemyTemplates != null && enemyData != null)
        {
            foreach (var template in enemyTemplates)
            {
                if (template != null)
                {
                    battle.Enemies.Spawn(enemyData, template.transform.position);
                }
            }
        }

        battle.StartBattle();
    }

    // GameScene의 턴 종료 버튼
    public void TurnEnd()
    {
        CurrentBattle?.TurnEnd();
    }

    private void ShowTurn(int turn)
    {
        if (turnText != null)
        {
            turnText.text = $"Current Turn : {turn}";
        }
    }

    private void Victory()
    {
        room.HandleVictory();
        if (rewards == null)
        {
            room.HandleRewardFinished();
            return;
        }
        rewards.OnRewardFinished += room.HandleRewardFinished;
        rewards.SetReward();
    }

    public void Close()
    {
        var battle = CurrentBattle;
        if (battle == null)
        {
            return;
        }
        CurrentBattle = null;
        battle.Turns.OnTurnChanged -= ShowTurn;
        battle.OnVictory -= Victory;
        battle.OnDefeat -= room.HandleDefeat;
        if (rewards != null)
        {
            rewards.OnRewardFinished -= room.HandleRewardFinished;
            rewards.Hide();
        }
        room = null;
        battle.Dispose();
        if (turnText != null)
        {
            turnText.text = string.Empty;
        }
    }

    private void OnDestroy()
    {
        Close();
    }
}
