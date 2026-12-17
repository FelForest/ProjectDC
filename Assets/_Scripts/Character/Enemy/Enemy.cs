using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(EnemyController), typeof(EnemyAnimationController))]
public class Enemy : Character
{
    public EnemyAnimationController AnimationController { get; private set; }
    public bool IsDead { get; private set; }
    private readonly CancellationTokenSource _deathCts = new();
    [SerializeField, Min(1)] private int actionCount = 1;
    private EnemyController controller;
    public EnemyMovement Movement { get; private set; }
    [SerializeField] private BuffUIController buffUIController;
    
    public BuffController BuffController { get; private set; }

    public event System.Action<Enemy> OnDeath;

    protected override void Initialize()
    {
        base.Initialize();
        controller = GetComponent<EnemyController>();
        AnimationController = GetComponent<EnemyAnimationController>();
        Movement = GetComponent<EnemyMovement>();
        if (Movement != null)
        {
            Movement.Init(Stat);
        }

        BuffController = GetComponent<BuffController>();

        if (BuffController == null)
        {
            BuffController = gameObject.AddComponent<BuffController>();
        }
    }

    void OnEnable()
    {
        if (Movement != null)
        {
            Movement.OnMove += AnimationController.SetMoving;
        }
        Health.OnDeath += Dead;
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
        Health.OnDeath -= Dead;
        AnimationController.OnDeathAnimationCompleted -= FinishDeath;
        if (buffUIController != null)
        {
            BuffController.OnBuffChanged -= buffUIController.OnBuffChanged;
            BuffController.OnBuffRemoved -= buffUIController.OnBuffRemoved;
        }
    }

    void Dead()
    {
        if (IsDead)
        {
            return;
        }
        IsDead = true;
        _deathCts.Cancel();
        foreach (var c in GetComponentsInChildren<Collider2D>())
        {
            c.enabled = false;
        }
        AnimationController.PlayDeath();
        OnDeath?.Invoke(this);
    }

    void FinishDeath()
    {
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        _deathCts.Cancel();
        _deathCts.Dispose();
    }

    public override void TakeDamage(int damage)
    {
        if (IsDead)
        {
            return;
        }
        base.TakeDamage(damage);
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
