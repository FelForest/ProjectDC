using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(PlayerObject))]
public class PlayerBulletController : MonoBehaviour
{
    private PlayerObject player;
    private readonly HashSet<ShootingBulletObject> activeBullets = new();
    private UniTaskCompletionSource completion;

    public void Register(ShootingBulletObject bullet)
    {
        if (activeBullets.Add(bullet))
        {
            bullet.OnCompleted += HandleBulletCompleted;
        }
    }

    private void HandleBulletCompleted(ShootingBulletObject bullet)
    {
        bullet.OnCompleted -= HandleBulletCompleted;
        if (activeBullets.Remove(bullet) && activeBullets.Count == 0)
        {
            completion?.TrySetResult();
        }
    }

    // 실린더가 발사를 마친 뒤에만 대기한다. 발사 사이에는 일시적으로 0발일 수 있다.
    public async UniTask WaitForAllBulletsAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (activeBullets.Count == 0)
        {
            return;
        }

        completion = new UniTaskCompletionSource();
        try
        {
            await completion.Task.AttachExternalCancellation(token);
        }
        finally
        {
            completion = null;
        }
    }

    public void ClearProjectiles()
    {
        foreach (var bullet in activeBullets)
        {
            bullet.OnCompleted -= HandleBulletCompleted;
            if (bullet != null)
            {
                bullet.Release();
            }
        }
        activeBullets.Clear();
        completion?.TrySetCanceled();
    }

    private void OnDestroy()
    {
        ClearProjectiles();
    }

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
        player = GetComponent<PlayerObject>();
    }
}
