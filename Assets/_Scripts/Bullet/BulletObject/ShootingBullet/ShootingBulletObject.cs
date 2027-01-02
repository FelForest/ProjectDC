using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ShootingBullet;
using UnityEngine;

public class ShootingBulletObject : BulletObject
{
    public Character Owner { get; private set; }
    private ShootingBulletMovement _movement;
    private BulletCollision _collision;
    public event Action<ShootingBulletObject> OnCompleted;
    [SerializeField, Min(0.1f)] private float maxLifetime = 3f;
    private Camera battleCamera;
    private float expiresAt;
    private bool inFlight;
    private int lease;
    
    [SerializeField] SpriteRenderer head;
    [SerializeField] SpriteRenderer body;
    

    void Awake()
    {
        _movement = GetComponent<ShootingBulletMovement>();
        _collision = GetComponent<BulletCollision>();
    }
    
    void OnEnable()
    {
        _collision.OnBulletHit += ApplyEffect;
        _collision.OnPenetrationExhausted += Release;
    }

    void OnDisable()
    {
        _collision.OnBulletHit -= ApplyEffect;
        _collision.OnPenetrationExhausted -= Release;
        if (inFlight)
        {
            // Unity는 비활성화 콜백 도중 재부모화를 허용하지 않는다.
            _movement.Stop();
            ReturnDisabledAsync(lease).Forget();
            NotifyCompleted();
        }
    }

    private async UniTask ReturnDisabledAsync(int disabledLease)
    {
        await UniTask.NextFrame();
        if (this != null && disabledLease == lease && !inFlight)
        {
            Release();
        }
    }

    private void OnDestroy()
    {
        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.Unregister(this);
        }
    }

    private void NotifyCompleted()
    {
        if (!inFlight)
        {
            return;
        }

        inFlight = false;
        OnCompleted?.Invoke(this);
    }

    public override void OnDespawn()
    {
        NotifyCompleted();
        _movement.Stop();
        Owner = null;
        battleToken = default;
        expiresAt = 0f;
        battleCamera = null;
        OnCompleted = null;
        base.OnDespawn();
    }
    
    private void Update()
    {
        if (!inFlight)
        {
            return;
        }

        if (battleToken.IsCancellationRequested || Time.time >= expiresAt ||
            (battleCamera != null && battleCamera.WorldToViewportPoint(transform.position).x > 1f))
        {
            Release();
        }
    }

    public void Fire()
    {
        battleCamera = Camera.main;
        expiresAt = Time.time + maxLifetime;
        inFlight = true;
        _movement.Fire();
    }

    public override void Setup(Bullet bullet)
    {
        lease++;
        base.Setup(bullet);
        
        head.color = bullet.HeadColor;
        body.color = bullet.BodyColor;
    }
    
    private CancellationToken battleToken;

    public void Setup(Character owner, CancellationToken token = default)
    {
        battleToken = token;
        Owner = owner;
        _collision.Initialized(Bullet.Stat.Penetration);
    }

    // 총알에 있는 effect를 들고와서 receiver에 적용
    void ApplyEffect(IEffectReceiver receiver)
    {
        if (!inFlight || battleToken.IsCancellationRequested)
        {
            return;
        }
        // 총알에 Effect 있는게 맞으니까 거기에서 가져와야지

        EffectContext context = new()
        {
            Target = receiver,
            Instigator = Owner,
            Effects = Bullet.Effects,
        };
        
        receiver.ApplyEffect(context);
    }
}
