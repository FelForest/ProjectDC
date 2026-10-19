using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Enemy : Character
{
    public EnemyAnimationController AnimationController { get; private set; }
    public bool IsDead { get; private set; }
    private readonly CancellationTokenSource _deathCts = new();
    [SerializeField] private EnemyActionProvider actionProvider;
    [SerializeField] private EnemyBehavior behavior;
    [SerializeField] private BuffUIController buffUIController;
    
    public BuffController BuffController { get; private set; }
    
    public EnemyStatComponent EnemyStat => (EnemyStatComponent)Stat;
    
    
    
    void Start()
    {
        Register();
    }

    protected override void Initialize()
    {
        base.Initialize();
        AnimationController = GetComponent<EnemyAnimationController>();
        if (AnimationController == null)
        {
            AnimationController = gameObject.AddComponent<EnemyAnimationController>();
        }
        
        BuffController = GetComponent<BuffController>();

        if (BuffController == null)
        {
            BuffController = gameObject.AddComponent<BuffController>();
        }
    }

    // 나중에는 외부에서 호출용
    public void Register()
    {
        EnemyManager.Instance.Register(this);
    }

    void OnEnable()
    {
        _healthComponent.OnDeath += Dead;
        AnimationController.OnDeathAnimationCompleted += FinishDeath;
        if (buffUIController != null)
        {
            BuffController.OnBuffChanged += buffUIController.OnBuffChanged;
            BuffController.OnBuffRemoved += buffUIController.OnBuffRemoved;
        }
    }

    void OnDisable()
    {
        _healthComponent.OnDeath -= Dead;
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
        EnemyManager.Instance.ReportDeath(this);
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

        // 나중에
        IEnemyAction action = behavior.GetAction(this, target, token);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, _deathCts.Token, this.GetCancellationTokenOnDestroy());
        try
        {
            await action.Execute(linkedCts.Token);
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
