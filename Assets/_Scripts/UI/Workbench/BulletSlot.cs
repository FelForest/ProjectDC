using UnityEngine;
using UnityEngine.UI;

public class BulletSlot : SlotBase<Bullet>
{
    protected Bullet _bullet;
    [SerializeField] protected BulletSlotIcon icon;

    public override void Setup(Bullet bullet)
    {
        base.Setup(bullet);
        _bullet = bullet;
        RefreshView();
    }

    protected override void RefreshView()
    {
        icon.Setup(_bullet);
        icon.gameObject.SetActive(true);
    }
}
