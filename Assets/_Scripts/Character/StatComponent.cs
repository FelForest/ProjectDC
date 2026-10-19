using UnityEngine;

public class StatComponent : MonoBehaviour
{
    [field: SerializeField] public CharacterStatData CharacterData { get; private set; }
    
    
    private int _maxHealth;
    public string Name { get; private set; }
    public Sprite Image { get; private set; }
    
    public virtual void Setup()
    {
        _maxHealth = CharacterData.MaxHealth;
        
        Name = CharacterData.Name;
        Image = CharacterData.Image;
    }
    
    public int GetMaxHealth()
    {
        return _maxHealth;
    }
    
    public int CalculateDamage(int damage)
    {
        // 값 처리
        int finalDamage = damage;
        
        return finalDamage;
    }
}
