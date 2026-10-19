using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum BulletPile
{
    Player,
    Draw,
    Discard
}

public class BulletManager : Singleton<BulletManager>
{
    [Header("테스트용")] [SerializeField] private BulletData[] bulletsData;

    public event Action OnPlayerBulletChanged;
    public event Action OnCombatBulletChanged;
    
    // 총알을 관리하는 리스트
    public List<Bullet> PlayerBullets { get; private set; }
    public List<Bullet> DrawPile { get; private set; }
    public List<Bullet> DiscardPile { get; private set; }
    
    public override void Setup()
    {
        base.Setup();
        
        Init();
        
        foreach (var data in bulletsData)
        {
            AddBullet(BulletPile.Player, new Bullet(data));
        }

        CombatStart();
    }

    void Init()
    {
        PlayerBullets = new List<Bullet>();
        DrawPile = new List<Bullet>();
        DiscardPile = new List<Bullet>();
    }

    void CombatStart()
    {
        DrawPile.Clear();
        DrawPile = new List<Bullet>(PlayerBullets);
    }
    
    public Bullet GetBullet()
    {
        if (DrawPile.Count == 0)
        {
            DrawPile = new List<Bullet>(DiscardPile);
            DiscardPile.Clear();
        }

        if (DrawPile.Count == 0)
        {
            return null;
        }
        
        Bullet currentBullet = DrawPile.First();
        DrawPile.RemoveAt(0);
        return currentBullet;
    }

    public void AddBullet(BulletPile pile, Bullet bullet)
    {
        if (bullet == null)
        {
            return;
        }
        
        switch (pile)
        {
            case BulletPile.Player:
                PlayerBullets.Add(bullet);
                break;
            case BulletPile.Draw:
                DrawPile.Add(bullet);
                break;
            case BulletPile.Discard:    
                DiscardPile.Add(bullet);
                break;
        }
    }

    public void RemoveBullet(BulletPile pile, Bullet bullet)
    {
        switch (pile)
        {
            case BulletPile.Player:
                PlayerBullets.Remove(bullet);
                break;
            case BulletPile.Draw:
                DrawPile.Remove(bullet);
                break;
            case BulletPile.Discard:
                DiscardPile.Remove(bullet);
                break;
        }
    }
}
