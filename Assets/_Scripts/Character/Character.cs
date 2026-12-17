using UnityEngine;

[RequireComponent(typeof(StatComponent))]

public abstract class Character : MonoBehaviour, IDamageable, IEffectReceiver
{
    public HealthStat Health => Stat.GetStat<HealthStat>();
    public StatComponent Stat { get; protected set; }
    
    [SerializeField] private HPUI healthUI;
    
    void Awake()
    {
        Stat = GetStatComponent();
        Stat.Setup();
        
        Initialize();
    }

    protected virtual StatComponent GetStatComponent()
    {
        return GetComponent<StatComponent>();
    }
    
    public virtual void TakeDamage(int damage)
    {
        int calculatedDamage = Stat.CalculateDamage(damage);
        
        if (calculatedDamage < 0)
        {
            // 기존 음수 피해의 회복 동작을 유지한다.
            Health.Heal(calculatedDamage == int.MinValue ? int.MaxValue : -calculatedDamage);
            return;
        }
        Health.TakeDamage(calculatedDamage);
    }

    protected virtual void Initialize()
    {
        healthUI?.Initialized(Health);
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
