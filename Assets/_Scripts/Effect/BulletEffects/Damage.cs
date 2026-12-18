using UnityEngine;

namespace Effects
{
    // 대상에게 데미지 주기
    public class Damage : Effect
    {
        public int damage;
        
        public override void Execute(IEffectReceiver target, IEffectReceiver instigator)
        {
            if (target is IDamageable damageable)
            {
                damageable.TryTakeDamage(damage);
            }
        }

        public Damage()
        {
            
        }

        public Damage(int damage)
        {
            this.damage = damage;
        }

        public override void Execute(IEffectReceiver target, int stack)
        {
            if (target is IDamageable damageable)
            {
                damageable.TryTakeDamage(stack);
            }
        }
    }
}


