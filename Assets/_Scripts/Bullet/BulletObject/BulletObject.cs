using UnityEngine;

public class BulletObject : MonoBehaviour
{
    public Bullet Bullet { get; protected set; }
    
    public virtual void Setup(Bullet bullet)
    {
        if (bullet != null)
        {
            this.Bullet = bullet;
        }
        else
        {
            Debug.LogWarning("Bullet object is null!");
            Bullet = null;
        }
    }
}
