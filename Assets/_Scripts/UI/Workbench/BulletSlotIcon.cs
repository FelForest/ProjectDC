using UnityEngine;
using UnityEngine.UI;

public class BulletSlotIcon : SlotIcon<Bullet>
{
    [SerializeField] private Image Head;
    [SerializeField] private Image Body;

    public override void Setup(Bullet bullet)
    {
        Head.color = bullet.HeadColor;
        Body.color = bullet.BodyColor;
    }
}
