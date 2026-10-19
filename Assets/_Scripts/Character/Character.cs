using UnityEngine;

[RequireComponent(typeof(HealthComponent))]
[RequireComponent(typeof(StatComponent))]

public abstract class Character : MonoBehaviour, IDamageable, IEffectReceiver
{
    protected HealthComponent _healthComponent;
    public StatComponent Stat { get; protected set; }
    
    [SerializeField] private HPUI healthUI;
    
    void Awake()
    {
        _healthComponent = GetComponent<HealthComponent>();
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
        
        _healthComponent.TakeDamage(calculatedDamage);
    }

    protected virtual void Initialize()
    {
        healthUI?.Initialized(_healthComponent);
        _healthComponent.Initialize(Stat.GetMaxHealth());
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
