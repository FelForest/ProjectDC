using UnityEngine;

public class ChamberBulletObject : BulletObject
{
    // 차있는 총알과 비어있는 총알 버전으로 만들고
    // 들어오는 bullet 값에서 body값 가져와서 색깔 보여주기

    [SerializeField] private SpriteRenderer full;
    [SerializeField] private SpriteRenderer empty;
    [SerializeField] [Range(0f, 1f)] private float alpha;

    public override void Setup(Bullet bullet)
    {
        base.Setup(bullet);

        if (bullet is not null)
        {
            full.color = bullet.BodyColor;
            
            var color = bullet.BodyColor;
            color.a = alpha;
            empty.color = color;
            
            full.gameObject.SetActive(true);
            empty.gameObject.SetActive(true);
        }
        else
        {
            full.gameObject.SetActive(false);
            empty.gameObject.SetActive(false);
        }
    }

    public void Fire()
    {
        full.gameObject.SetActive(false);
        Bullet = null;
    }

    public void Empty()
    {
        empty.gameObject.SetActive(false);
    }
}
