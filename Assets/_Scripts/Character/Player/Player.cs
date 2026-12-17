using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : Character, ITurnActor
{
    [SerializeField] private GameObject bulletPosition;
    [SerializeField] private Cylinder cylinder;
    private CancellationToken battleToken;

    public void BeginBattle(CancellationToken token)
    {
        battleToken = token;
        if (pile == null || pile.PlayerPile.Count == 0)
        {
            Setup();
        }
        else
        {
            pile.ResetBattle();
        }
    }

    public void EndBattle()
    {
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
    }

    public async UniTask Behave(CancellationToken token)
    {
        await cylinder.Fire(token);
    }
    
    // 고민이 쪼가 되긴하는데 일단 여기에 넣어 놓을게
    [SerializeField] public BattlePile pile;
    
    public BattlePile Pile => pile;
    
    
    // 시스템에서도 설정 해야하면 이것도 적는게 맞겠지
    public void Setup()
    {
        if (!pile)
        {
            GameObject pillObject = new GameObject("Pile");
            pillObject.transform.SetParent(transform, false);
            
            pile = pillObject.AddComponent<BattlePile>();
        }

        if (Stat.CharacterData is PlayerData playerData)
        {
            pile.Setup(playerData.Bullets);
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
