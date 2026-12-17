using System.Collections.Generic;
using UnityEngine;

public class PlayerBulletController : MonoBehaviour
{
    [SerializeField] private StatComponent stat;
    [SerializeField] private BattlePile pile;

    
    public bool TryDraw(out List<Bullet> bullets)
    {
        return pile.TryDraw(stat.GetStat<DrawStat>().DrawCount, out bullets);
    }

    public void Discard(Bullet bullet)
    {
        pile.Discard(bullet);
    }

    void Awake()
    {
        stat = GetComponent<StatComponent>();
    }
}
