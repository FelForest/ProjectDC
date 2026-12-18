using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerBulletController : MonoBehaviour
{
    private Player player;

    
    public bool TryDraw(out List<Bullet> bullets)
    {
        return player.Pile.TryDraw(player.Stat.GetStat<DrawStat>().DrawCount, out bullets);
    }

    public void Discard(Bullet bullet)
    {
        player.Pile.Discard(bullet);
    }

    void Awake()
    {
        player = GetComponent<Player>();
    }
}
