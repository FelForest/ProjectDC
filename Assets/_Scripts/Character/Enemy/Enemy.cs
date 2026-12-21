using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(EnemyController), typeof(EnemyAnimationController))]
public class Enemy : Character, IPoolable<Enemy>
{
    public event System.Action<Enemy> OnRelease;
    private bool isReleased;
    private Collider2D[] colliders;
    private bool[] initialColliderStates;

    [field: SerializeField] public EnemyType Role { get; private set; }
    public EnemyAnimationController AnimationController { get; private set; }
    private CancellationTokenSource _deathCts = new();
    [SerializeField, Min(1)] private int actionCount = 1;
    private EnemyController controller;
    public EnemyMovement Movement { get; private set; }
    [SerializeField] private BuffUIController buffUIController;
    
    public BuffController BuffController { get; private set; }

    public event System.Action<Enemy> OnDeath;

    public void Setup(EnemySpawnInfo info)
    {
        var stat = new StatContainer(info.Health, info.Stats);
        SetupCharacter(info.Data.CharacterData, stat);
        if (controller == null)
        {
            controller = GetComponent<EnemyController>();
            AnimationController = GetComponent<EnemyAnimationController>();
            Movement = GetComponent<EnemyMovement>();
            BuffController = GetComponent<BuffController>();
            if (BuffController == null)
            {
                BuffController = gameObject.AddComponent<BuffController>();
            }

            colliders = GetComponentsInChildren<Collider2D>(true);
            initialColliderStates = System.Array.ConvertAll(colliders, collider => collider.enabled);
        }

        Movement?.Init(Stat);
    }

    public void OnSpawn()
    {
        isReleased = false;
        _deathCts = new CancellationTokenSource();
        AnimationController.ResetDeath();
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = initialColliderStates[i];
        }
    }

    public void OnDespawn()
    {
        _deathCts.Cancel();
        _deathCts.Dispose();
        _deathCts = null;
        BuffController.Clear();
    }

    public void Release()
    {
        if (isReleased)
        {
            return;
        }

        isReleased = true;
        OnRelease?.Invoke(this);
    }

    void OnEnable()
    {
        if (Movement != null)
        {
            Movement.OnMove += AnimationController.SetMoving;
        }
        AnimationController.OnDeathAnimationCompleted += FinishDeath;
        if (buffUIController != null)
        {
            BuffController.OnBuffChanged += buffUIController.OnBuffChanged;
            BuffController.OnBuffRemoved += buffUIController.OnBuffRemoved;
        }
    }

    void OnDisable()
    {
        if (Movement != null)
        {
            Movement.OnMove -= AnimationController.SetMoving;
        }
        AnimationController.OnDeathAnimationCompleted -= FinishDeath;
        if (buffUIController != null)
        {
            BuffController.OnBuffChanged -= buffUIController.OnBuffChanged;
            BuffController.OnBuffRemoved -= buffUIController.OnBuffRemoved;
        }
    }

    protected override void OnDead()
    {
        _deathCts.Cancel();
        foreach (var c in colliders)
        {
            c.enabled = false;
        }
        OnDeath?.Invoke(this);
        AnimationController.PlayDeath();
    }

    void FinishDeath()
    {
        Release();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _deathCts?.Cancel();
        _deathCts?.Dispose();
    }

    public async UniTask BeforeAct(CancellationToken token)
    {
        if (IsDead)
        {
            return;
        }
        token.ThrowIfCancellationRequested();

        await BuffController.BeforeAct(this, token);

        // 예:
        // 화상, 독 등의 턴 시작 효과
        // 등장 연출
        // 행동 준비 연출

        await UniTask.Yield(token);
    }


    // 실제 행동
    public async UniTask Act(Character target, CancellationToken token)
    {
        if (IsDead)
        {
            return;
        }
        token.ThrowIfCancellationRequested();

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, _deathCts.Token, this.GetCancellationTokenOnDestroy());
        try
        {
            for (int remaining = actionCount; remaining > 0; remaining--)
            {
                // 한 행동권당 이동 후 재선택을 한 번만 허용한다.
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    linkedCts.Token.ThrowIfCancellationRequested();
                    if (IsDead || target == null)
                    {
                        return;
                    }
                    var action = controller.Select(this, target);
                    if (action == null)
                    {
                        return;
                    }
                    if (await action.Execute(this, target, linkedCts.Token))
                    {
                        break;
                    }
                }
            }
        }
        catch (System.OperationCanceledException) when (IsDead && !token.IsCancellationRequested)
        {
            return;
        }

        await UniTask.Yield(token);
    }


    // 턴 행동 후
    public async UniTask AfterAct(CancellationToken token)
    {
        if (IsDead)
        {
            return;
        }
        token.ThrowIfCancellationRequested();
        
        await BuffController.AfterAct(this, token);

        // 예:
        // 턴 종료 상태이상
        // 버프 지속시간 감소
        // 행동 종료 연출

        await UniTask.Yield(token);
    }
}
