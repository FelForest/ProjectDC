using UnityEngine;

public abstract class Character : MonoBehaviour, IDamageable, IEffectReceiver
{
    public StatContainer Stat { get; private set; }
    public CharacterData Data { get; private set; }
    public bool IsDead => Stat.GetStat<HealthStat>().IsDead;
    
    [SerializeField] private HPUI healthUI;
    
    protected void SetupCharacter(CharacterData data)
    {
        if (data == null)
        {
            throw new System.InvalidOperationException($"{name}에 CharacterData가 연결되지 않았습니다.");
        }

        SetupCharacter(data, new StatContainer(data));
    }

    protected void SetupCharacter(CharacterData data, StatContainer stat)
    {
        if (Stat != null && Stat.TryGetStat<HealthStat>(out var previousHealth))
        {
            previousHealth.OnDeath -= OnDead;
        }

        Data = data;
        Stat = stat;
        var health = Stat.GetStat<HealthStat>();
        health.OnDeath += OnDead;
        healthUI?.Initialized(health);
    }

    public bool TryTakeDamage(int damage)
    {
        if (Stat == null || !Stat.TryGetStat<HealthStat>(out var health))
        {
            return false;
        }

        int calculatedDamage = Stat.CalculateDamage(damage);
        
        if (calculatedDamage < 0)
        {
            // 기존 음수 피해의 회복 동작을 유지한다.
            return health.Heal(calculatedDamage == int.MinValue ? int.MaxValue : -calculatedDamage);
        }
        return health.TakeDamage(calculatedDamage);
    }

    protected abstract void OnDead();

    protected virtual void OnDestroy()
    {
        if (Stat != null && Stat.TryGetStat<HealthStat>(out var health))
        {
            health.OnDeath -= OnDead;
        }
    }

    
    // 외부에서 호출 되면 순차적으로 작동 하도록 만들어야함
    public void ApplyEffect(EffectContext context)
    {
        if (context.Effects is null)
        {
            Debug.Log(gameObject.name + " has no effects");
            return;
        }
        
        foreach (Effects.Effect effect in context.Effects)
        {
            effect.Execute(context.Target, context.Instigator);
        }
    }
}
