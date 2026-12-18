public interface IDamageable
{ 
    // 음수 피해에 의한 회복을 포함해 체력이 실제로 변경되면 true.
    bool TryTakeDamage(int damage);
}
