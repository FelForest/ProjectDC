using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Splines;

public class CartridgeBelt : MonoBehaviour
{

    public event Action OnNotEnoughBullets;
    
    
    [Header("덱")] 
    [SerializeField] 
    private PlayerBulletController bulletController;
    
    
    
    // 라인
    [Header("슬롯")] 
    [field: SerializeField] private SplineContainer CartridgeView { get; set; }
    
    // 한번에 올라오는 슬롯 갯수 -> 이거 변경 안될거 같은데 

    [Header("탄띠 정보")] 
    [field: SerializeField] [Range(1, 10)] private int SlotCount;
    private const int visibleSlotCount = 10;
    private const int extraSlot = 2;
    private int TotalSlotCount =>  visibleSlotCount * 2 + extraSlot;
    private int StartSlotIndex => (TotalSlotCount - 2) / 2;
    private int EndSlotIndex =>  StartSlotIndex - visibleSlotCount; 
    
    private List<CartridgeSlot> visibleSlots = new List<CartridgeSlot>();

    private List<Bullet> bullets;
    
    public bool CanChangeSlots { get; private set;}

    void Awake()
    {
        CanChangeSlots = true;
    }
    
    private float catridgeGap;
    Spline spline=> CartridgeView.Spline;
    
    Vector3 GetSlotPosition(int i)
    {
        float t = (i + 0.5f) / (float)(TotalSlotCount);
        return spline.EvaluatePosition(t);
    }
    
    // 생성 -> 위치 업데이트 방식으로 구현하기
    // 일단 생성 하고 원하는 위치에 가는거 부터 하기
    
    public async UniTask FillCartridgeSlots(CancellationToken battleToken)
    {
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            battleToken,
            this.GetCancellationTokenOnDestroy()
        );

        var token = linkedCts.Token;
        // 직전 방에서 취소된 리필의 finally가 끝난 뒤 시작한다.
        if (!CanChangeSlots)
        {
            await UniTask.WaitUntil(() => CanChangeSlots, cancellationToken: token);
        }
        token.ThrowIfCancellationRequested();
        
        try
        {
            CanChangeSlots = false;

            Vector3 startPosition = GetSlotPosition(0);

            await ClearCartridgeSlots(token);
            
            // 여기에 필요한 총알 갯수가 적으면 가져오기
            bullets = await ReFillBullet(token);
            token.ThrowIfCancellationRequested();

            for (int i = StartSlotIndex; i > EndSlotIndex; i--)
            {
                token.ThrowIfCancellationRequested();
                
                CartridgeSlot cartridge = CartridgeCreator.Instance.CreateCartridge(transform);
                cartridge.transform.SetLocalPositionAndRotation(startPosition, Quaternion.identity);
                visibleSlots.Add(cartridge);

                
                // 이거 이렇게 하지 말고 bullet를 받아와서 그거에 맞춰서 해야할듯
                
                int bulletIndex = StartSlotIndex - i;
                
                if (bulletIndex < bullets.Count)
                {
                    SetupBullet(cartridge, bullets[bulletIndex]);
                }

                Vector3 splinePosition = GetSlotPosition(i);
                UpdateSlotPosition(cartridge, splinePosition, battleToken).Forget();

                await UniTask.Delay(100, cancellationToken: token);
            }

            await UniTask.Yield(token);
        }
        finally
        {
            CanChangeSlots = true;
        }
        
        
    }

    public void ResetBattle()
    {
        foreach (var slot in visibleSlots)
        {
            if (slot == null)
            {
                continue;
            }
            slot.RemoveBullet();
            slot.gameObject.SetActive(false);
            Destroy(slot.gameObject);
        }
        visibleSlots.Clear();
        bullets = null;
    }

    void SetupBullet(CartridgeSlot cartridge, Bullet bullet)
    {
        cartridge.AddBullet(bullet);
    }
    

    async UniTask UpdateSlotPosition(CartridgeSlot slot, Vector3 targetPosition, CancellationToken token)
    {
        // time = distance / speed
        
        
        
        while (slot != null && Vector3.Distance(slot.transform.localPosition, targetPosition) > Mathf.Epsilon)
        {
            slot.transform.localPosition = Vector3.MoveTowards(slot.transform.localPosition,  targetPosition, 1.0f * Time.deltaTime);
            await UniTask.Yield(token);
        }

        token.ThrowIfCancellationRequested();
        if (slot != null)
        {
            slot.transform.localPosition = targetPosition;
        }
    }

    async UniTask ClearCartridgeSlots(CancellationToken token)
    {
        if (visibleSlots.Count == 0)
        {
            return;
        }

        List<UniTask> tasks = new();
        
        foreach (CartridgeSlot cartridge in visibleSlots)
        {
            tasks.Add(ReleaseSlot(cartridge, token));
        }

        await UniTask.WhenAll(tasks);
        
        visibleSlots.Clear();
    }
    
    
    async UniTask ReleaseSlot(CartridgeSlot cartridge, CancellationToken token)
    {
        Vector3 endPosition = GetSlotPosition(TotalSlotCount - 1);
        
        await UpdateSlotPosition(cartridge, endPosition, token);
        
        token.ThrowIfCancellationRequested();
        // 버린 더미로 반환
        if (cartridge != null)
        {
            var bullet = cartridge.RemoveBullet();
            if (bullet != null)
            {
                bulletController.Discard(bullet);
            }
            Destroy(cartridge.gameObject);
        }
    }

    async UniTask<List<Bullet>> ReFillBullet(CancellationToken token)
    {
        await UniTask.Delay(100, cancellationToken: token);

        if (!bulletController.TryDraw(out List<Bullet> reFillBullet))
        {
            // 대충 총알이 부족해 이벤트 발생 필요
            OnNotEnoughBullets?.Invoke();
        }
        
        return reFillBullet;
    }
}
