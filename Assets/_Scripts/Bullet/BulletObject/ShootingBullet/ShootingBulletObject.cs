using System.Threading;
using ShootingBullet;
using Effects;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class ShootingBulletObject : BulletObject
{
    public Character Owner { get; private set; }
    private ShootingBulletMovement _movement;
    private BulletCollision _collision;
    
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
    }

    void OnDisable()
    {
        _collision.OnBulletHit -= ApplyEffect;
    }
    
    private void Update()
    {
        if (battleToken.IsCancellationRequested)
        {
            Destroy(gameObject);
        }
    }

    public void Fire()
    {
        _movement.Fire();
    }

    public override void Setup(Bullet bullet)
    {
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
        if (battleToken.IsCancellationRequested)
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
