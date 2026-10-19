using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;


// 전투용 턴 시스템
//
// 전투 시작
//  └─ 카트리지 초기 리필
//
// 턴 진행
//  ├─ 플레이어 행동
//  ├─ 플레이어 행동 종료
//  ├─ 플레이어 후처리
//  ├─ 몬스터 턴
//  │   ├─ 몬스터 사전 상태이상
//  │   ├─ 몬스터 행동
//  │   └─ 몬스터 사후 상태이상
//  ├─ 턴 증가
//  └─ 카트리지 리필
//


public class TurnSystem : Singleton<TurnSystem>
{
    public int TurnCount { get; private set; }
    
    [SerializeField] CartridgeBelt cartridgeBelt;
	[SerializeField] TextMeshProUGUI turnText;
    [SerializeField] private Player player;
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private BattleSystem battleSystem;
    
    CancellationTokenSource _battleCts;

    private bool _canTurnEnd;
    private bool _isBattleOver;

    void OnEnable()
    {
        if (battleSystem == null)
        {
            battleSystem = FindFirstObjectByType<BattleSystem>();
        }
        if (battleSystem != null)
        {
            battleSystem.OnBattleEnd += StopTurnLoop;
        }
    }

    void OnDisable()
    {
        if (battleSystem != null)
        {
            battleSystem.OnBattleEnd -= StopTurnLoop;
        }
        StopTurnLoop();
    }

    void OnDestroy()
    {
        _battleCts?.Cancel();
        _battleCts?.Dispose();
    }

    void Start()
    {
        StartBattle().Forget();
    }

    async UniTask StartBattle()
    {
        BattleInit();
        Setup();

        try
        {
            // 전투 시작 시 카트리지 초기 리필
            if (cartridgeBelt != null)
            {
                await cartridgeBelt.FillCartridgeSlots(_battleCts);
            }

            if (_isBattleOver)
            {
                return;
            }
            
            _canTurnEnd = true;
        }
        catch (OperationCanceledException)
        {
            //
        }
    }
    
    
    public void TurnEnd()
    {
        if (!_canTurnEnd || _isBattleOver)
        {
            return;
        }

        _canTurnEnd = false;
        
        // 이벤트 발생
        RunTurnLoop().Forget();
    }
    
    async UniTask RunTurnLoop()
    {
        try
        {
            await RunTurnActions();
        }
        catch (OperationCanceledException) when (_isBattleOver || _battleCts == null || _battleCts.IsCancellationRequested)
        {
            // 전투 종료에 따른 정상적인 취소.
        }
    }

    async UniTask RunTurnActions()
    {
        CancellationToken token = _battleCts.Token;
        
        if (player != null)
        {
            await player.Behave(token);
        }

        if (_isBattleOver)
        {
            return;
        }
        
        // 몬스터 행동
        if (enemyManager != null)
        {
            await enemyManager.Behave(token);
        }

        if (_isBattleOver)
        {
            return;
        }
        
        // 플레이어 몬스터 턴이 끝나면 턴 증가
        TurnCount++;
        
        SetTurnText(TurnCount);
        
        if (cartridgeBelt != null)
        {
            await cartridgeBelt.FillCartridgeSlots(_battleCts);
        }

        if (!_isBattleOver)
        {
            _canTurnEnd = true;
        }
    }

    public void BattleInit()
    {
        TurnCount = 0;
        SetTurnText(TurnCount);
        battleSystem?.BeginBattle();
        
        _battleCts?.Cancel();
        _battleCts?.Dispose();
        
        _battleCts = new CancellationTokenSource();
        
        _canTurnEnd = false;
        _isBattleOver = false;
    }
    
    void SetTurnText(int turn)
    {
        if (turnText != null)
        {
            turnText.text = "Current Turn : " + turn;
        }
    }

    void StopTurnLoop()
    {
        if (_isBattleOver)
        {
            return;
        }
        
        _isBattleOver = true;
        _canTurnEnd = false;
        
        _battleCts?.Cancel();
    }

    void Setup()
    {
        if (player != null)
        {
            player.Setup();
        }
    }
}
