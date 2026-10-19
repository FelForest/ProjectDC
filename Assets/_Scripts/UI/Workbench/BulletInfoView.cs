using UnityEngine;

public class BulletInfoView : InfoView<Bullet>
{
    [SerializeField] private ModuleSlot[] moduleSlots;
    
    public override void Show(Bullet bullet)
    {
        base.Show(bullet);

        for (int i = 0; i < bullet.Modules.Length; i++)
        {
            moduleSlots[i].Setup(bullet.Modules[i]);
            moduleSlots[i].gameObject.SetActive(true);
        }
    }

    public override void Hide()
    {
        base.Hide();

        for (int i = 0; i < moduleSlots.Length; i++)
        {
            moduleSlots[i].gameObject.SetActive(false);
        }
    }
}
