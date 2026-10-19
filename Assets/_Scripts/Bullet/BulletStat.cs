using UnityEngine;

[CreateAssetMenu(fileName = "BulletStat", menuName = "Bullet/Stat")]

public class BulletStat : ScriptableObject
{
    // 데미지
    // 관통횟수
    
    // 총알 속도는 똑같은건데 몰겠따
    
    [field: SerializeField] public int Damage { get; set; }
    [field: SerializeField] public int Penetration { get; set; }
    
}
