using System.Collections.Generic;
using UnityEngine;

// 전투에서 사용되는 덱들을 관리하기 위한 것
// Draw, Discard, Exhaust



public class BattlePile : MonoBehaviour
{
    private List<Bullet> _drawPile = new List<Bullet>();
    private List<Bullet> _discardPile = new List<Bullet>();
    private List<Bullet> _hand = new List<Bullet>();
    private List<Bullet> _playerPile = new List<Bullet>();
    
    public IReadOnlyList<Bullet> DrawPile => _drawPile;
    public IReadOnlyList<Bullet> DiscardPile => _discardPile;
    public IReadOnlyList<Bullet> Hand => _hand;
    public IReadOnlyList<Bullet> PlayerPile => _playerPile;


    public void Initialize()
    {
        
    }

    private void CreatePlayerPile(List<BulletData> bulletData)
    {
        _playerPile.Clear();
        
        foreach (var data in bulletData)
        {
            _playerPile.Add(new Bullet(data));
        }
    }

    public void Setup(List<BulletData> bulletData)
    {
        CreatePlayerPile(bulletData);
        ResetBattle();
    }

    public void ResetBattle()
    {
        
        _drawPile = new List<Bullet>(_playerPile);
        
        _discardPile.Clear();
        _hand.Clear();
        
        Shuffle(_drawPile);
    }

    
    // Fisher-Yates Shuffle
    void Shuffle(List<Bullet> pile)
    {
        // 대충 맨 뒤에 부터 하나씩 선택
        // 그 전 인덱스에서 랜덤 값 호출
        // 현재 인덱스랑 랜덤 뽑 인덱스랑 교환

        for (int i = pile.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pile[i], pile[j]) = (pile[j], pile[i]);
        }
    }

    public Bullet Draw()
    {
        if (_drawPile.Count == 0)
        {
            //Debug.Log("_drawPile.Count == 0");
            Reload();
        }

        // 아에 카드 덱이 없다고 판단
        if (_drawPile.Count == 0)
        {
            return null;
        }
        
        // 앞에서 뽑으면 이동 비용 발생 고로 뒤에서 뽑기
        Bullet bullet = _drawPile[^1];
        _drawPile.RemoveAt(_drawPile.Count - 1);
        
        return bullet;
    }

    public void Discard(Bullet bullet)
    {
        _discardPile.Add(bullet);
    }

    void Reload()
    {
        _drawPile.AddRange(_discardPile);
        _discardPile.Clear();
        
        Shuffle(_drawPile);
    }

    public bool TryDraw(int drawCount, out List<Bullet> bullets)
    {
        bullets = new List<Bullet>();
        for (int i = 0; i < drawCount; i++)
        {
            Bullet bullet = Draw();
            if (bullet != null)
            {
                bullets.Add(bullet);
            }
        }
        
        return bullets.Count == drawCount;
    }
}
