using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerObject : Character, ITurnActor
{
    [SerializeField] private GameObject bulletPosition;
    [SerializeField] private Cylinder cylinder;
    private PlayerBulletController bulletController;
    private CancellationToken battleToken;
    public Player Player { get; private set; }
    public BattlePile Pile => Player.Pile;

    public event System.Action<PlayerObject> OnDeath;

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
        try
        {
            bulletObject.Setup(this, battleToken);
            bulletController.Register(bulletObject);
            bulletObject.Fire();
        }
        catch
        {
            bulletObject.Release();
            throw;
        }
    }

    public async UniTask Behave(CancellationToken token)
    {
        await cylinder.Fire(token);
        await bulletController.WaitForAllBulletsAsync(token);
    }
    
    public void Setup(Player player)
    {
        Player = player ?? throw new System.ArgumentNullException(nameof(player));
        SetupCharacter(player.Data.CharacterData, player.Stat);
        bulletController = GetComponent<PlayerBulletController>();
        if (bulletController == null)
        {
            throw new System.InvalidOperationException("PlayerObject에 PlayerBulletController가 필요합니다.");
        }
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
