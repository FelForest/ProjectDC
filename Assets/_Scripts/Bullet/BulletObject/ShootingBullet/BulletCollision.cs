using System;
using UnityEngine;


namespace ShootingBullet
{
    public class BulletCollision : MonoBehaviour
    {
        public event Action<IEffectReceiver> OnBulletHit;
        public event Action OnPenetrationExhausted;

        private int penetrationCount = 0;
        
        void OnTriggerEnter2D(Collider2D other)
        {
            if (penetrationCount > 0 && other.TryGetComponent(out IEffectReceiver receiver))
            {
                penetrationCount--;
                OnBulletHit?.Invoke(receiver);

                if (penetrationCount == 0)
                {
                    OnPenetrationExhausted?.Invoke();
                }
            }
        }

        public void Initialized(int penetration)
        {
            penetrationCount = Mathf.Max(1, penetration);
        }
    }
}

