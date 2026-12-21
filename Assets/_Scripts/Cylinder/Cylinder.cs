using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Splines;

public class Cylinder : MonoBehaviour
{
    [SerializeField] private GameObject cylinder;

    private float _gap;
    
    public event Action OnTurnEnd;
    public event Action<Bullet> OnFire;
    
    private bool _canFire = true;
    
    [field : SerializeField] private PlayerBulletController PlayerBulletController {get; set;}
    [field : SerializeField] private PlayerObject Player {get; set;}
    
    [SerializeField] private float rotateTime = 0.5f;
    [SerializeField] private float waitTime = 0.5f;
    [SerializeField] private float emptyTime = 0.1f;

    [SerializeField] private Chamber[] chambers;

    
    // 라인 따라 챔버 놓기
    void Setup()
    {
        _gap = 1.0f / chambers.Length;   
        cylinder.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
    }

    void Awake()
    {
        Setup();
    }

    public void ResetBattle()
    {
        if (cylinder != null)
        {
            Setup();
        }
        foreach (var chamber in chambers)
        {
            if (chamber != null)
            {
                chamber.ResetBattle();
            }
        }
    }

    public async UniTask Fire(CancellationToken token)
    {
        if (_canFire)
        {
            _canFire = false;
            try
            {
                token.ThrowIfCancellationRequested();
                await UpdateChamberRotate(token);
                token.ThrowIfCancellationRequested();
                OnTurnEnd?.Invoke();
            }
            finally
            {
                _canFire = true;
            }
        }

        await Empty(token);
    }
    
    public async UniTask Empty(CancellationToken token)
    {
        // 발사 후 호출
        for (int i = chambers.Length - 1; i >= 0; i--)
        {
            token.ThrowIfCancellationRequested();
            ChamberEmpty(i);
            await UniTask.WaitForSeconds(emptyTime, cancellationToken: token);
        }
    }

    async UniTask UpdateChamberRotate(CancellationToken token)
    {
        // 챔버 숫자만큼 회전, 회전이 끝나면 일정 시간 대기
        for (int i = 1; i <= chambers.Length; i++)
        {
            await RotateChamber(i, token);
        }
    }

    async UniTask RotateChamber(int index, CancellationToken token)
    {
        float targetAngle = 360.0f * _gap * index;
        float time = 0.0f;
        float t = 0.0f;
        Quaternion startRotation = cylinder.transform.rotation;
        
        while (time < rotateTime)
        {
            time += Time.deltaTime;
            t = time / rotateTime;
            cylinder.transform.rotation = Quaternion.Lerp(startRotation, Quaternion.Euler(0.0f, 0.0f, targetAngle), t);
            await UniTask.Yield(token);
        }
        cylinder.transform.rotation = Quaternion.Euler(0.0f, 0.0f, targetAngle);
        token.ThrowIfCancellationRequested();
        ChamberFire(index);

        await UniTask.WaitForSeconds(waitTime, cancellationToken: token);
    }

    private void ChamberFire(int index)
    {
        int i = (index + chambers.Length) % (chambers.Length);
        var useBullet = chambers[i].Fire();

        if (useBullet != null) 
        {
            OnFire?.Invoke(useBullet);
            PlayerBulletController.Discard(useBullet);
        }
    }

    private void ChamberEmpty(int index)
    {
        chambers[index].Empty();
    }
    
}
