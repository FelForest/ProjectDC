using UnityEngine;

public class PlayerBulletStats : MonoBehaviour
{
    [field: SerializeField]
    public int DrawCount { get; private set; } = 6;
    
    public int MaxDrawCount { get; private set; } = 10;
}
