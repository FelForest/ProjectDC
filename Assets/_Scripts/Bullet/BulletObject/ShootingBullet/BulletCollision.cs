using System;
using UnityEngine;
using System;


namespace ShootingBullet
{
    public class BulletCollision : MonoBehaviour
    {
        public event Action<IEffectReceiver> OnBulletHit;

        private int penetrationCount = 0;
        
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out IEffectReceiver receiver))
            {
                OnBulletHit?.Invoke(receiver);
                
                penetrationCount--;
                
                if (penetrationCount <= 0)
                {
                    Destroy(gameObject);
                }
            }
        }

        public void Initialized(int penetration)
        {
            penetrationCount = penetration;
        }
    }
}

