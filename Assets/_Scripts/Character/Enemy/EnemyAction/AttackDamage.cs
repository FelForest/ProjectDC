namespace Effects
{
    // 고정 수치 Damage와 별도로 공격 시점의 적 공격력을 사용한다.
    [System.Serializable]
    public sealed class AttackDamage : Effect
    {
        public override void Execute(IEffectReceiver target, IEffectReceiver instigator)
        {
            if (instigator is Enemy enemy && target is IDamageable receiver &&
                enemy.Stat.TryGetStat<AttackStat>(out var attack))
            {
                receiver.TryTakeDamage(attack.AttackDamage);
            }
        }
    }
}
