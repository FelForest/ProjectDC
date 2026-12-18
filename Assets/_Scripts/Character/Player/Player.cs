using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Player : Character, ITurnActor
{
    [SerializeField] private PlayerData playerData;
    public override CharacterData Data => playerData != null ? playerData.CharacterData : throw new System.InvalidOperationException("Player에 PlayerData가 연결되지 않았습니다.");
    [SerializeField] private GameObject bulletPosition;
    [SerializeField] private Cylinder cylinder;
    private PlayerBulletController bulletController;
    private CancellationToken battleToken;
    public BattlePile Pile { get; } = new();

    public event System.Action<Player> OnDeath;

    protected override void OnDead()
    {
        OnDeath?.Invoke(this);
    }

    public void BeginBattle(CancellationToken token)
    {
        battleToken = token;
        Pile.ResetBattle();
    }

    public void EndBattle()
    {
        bulletController?.ClearProjectiles();
        if (cylinder != null)
        {
            cylinder.ResetBattle();
        }
    }

    public void Fire(Bullet bullet)
    {
        ShootingBulletObject bulletObject = BulletObjectCreator.Instance.CreateBulletObject<ShootingBulletObject>(bullet, bulletPosition.transform);
        bulletObject.Setup(this, battleToken);
        bulletObject.Fire();
        bulletController.Register(bulletObject);
    }

    public async UniTask Behave(CancellationToken token)
    {
        await cylinder.Fire(token);
        await bulletController.WaitForAllBulletsAsync(token);
    }
    
    protected override void Initialize()
    {
        base.Initialize();
        bulletController = GetComponent<PlayerBulletController>();
        if (bulletController == null)
        {
            throw new System.InvalidOperationException("Player에 PlayerBulletController가 필요합니다.");
        }

        if (playerData.BulletSet == null)
        {
            throw new System.InvalidOperationException("PlayerData에 초기 BulletSet이 연결되지 않았습니다.");
        }

        Pile.Setup(playerData.BulletSet.Bullets);
    }

    void OnEnable()
    {
        cylinder.OnFire += Fire;
    }

    void OnDisable()
    {
        cylinder.OnFire -= Fire;
    }
}
