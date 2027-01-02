# 총알 한 발이 덱에서 실린더로 이동하는 과정

플레이어가 모듈을 장착한 총알은 발사 후 다시 뽑아 쓸 수 있어야 한다. [BattlePile](../../Assets/_Scripts/Battle/BattlePile.cs)은 보유 목록을 유지하고 같은 [Bullet](../../Assets/_Scripts/Bullet/Bullet.cs) 참조를 뽑기와 버리기 목록 사이에서 이동시킨다.

[목차](../README.md) · [턴 진행](../Combat/TurnSystem.md) · [저장 시 총알 변환](../Data/SaveAndResume.md)

## 한 발의 위치를 추적하기

| 시점 | 전투 중 해당 참조를 찾을 곳 |
|---|---|
| 전투 준비 | ResetBattle이 PlayerPile의 참조들을 DrawPile로 복사하고 섞는다. |
| 리필 | Draw가 마지막 원소를 제거하면 [탄띠](../../Assets/_Scripts/CartridgeBelt/CartridgeBelt.cs)가 결과를 받아 슬롯에 연결한다. |
| 장전 | [Chamber](../../Assets/_Scripts/Cylinder/Chamber.cs)가 비어 있고 드래그 대상이 유효하면 [CartridgeSlot](../../Assets/_Scripts/CartridgeBelt/CartridgeSlot.cs)의 RemoveBullet 반환값을 보관한다. |
| 발사 | Chamber.Fire가 자신의 참조를 비우고 반환한다. Cylinder가 OnFire를 보낸 다음 Discard를 호출한다. 비행 중 발사체도 같은 데이터를 참조할 수 있다. |
| 미장전 | 다음 리필에서 이전 슬롯을 정리할 때 남은 탄을 꺼내 Discard한다. |

위 과정 내내 PlayerPile은 보유 목록이다. Hand 필드는 존재하지만 이 Draw 경로에서는 채우지 않는다. Discard는 단순 추가이므로 중복 방지는 호출하는 쪽에서 참조를 비우는 순서에 의존한다.

## 덱이 부족하면 어디까지 뽑는가?

DrawPile이 비어 있을 때만 DiscardPile을 가져와 비우고 섞는다. 기존 뽑기 목록의 마지막 탄을 우선 사용한 뒤 부족한 수량을 보충한다. 다음은 실제 셔플 코드다.

```csharp
for (int i = pile.Count - 1; i > 0; i--)
{
    int j = Random.Range(0, i + 1);
    (pile[i], pile[j]) = (pile[j], pile[i]);
}
```

Fisher–Yates로 n개를 섞는 시간은 O(n)이다. 목록 끝에서 한 발을 꺼낼 때는 나머지 원소 이동이 없어 O(1)이다. Reload가 필요하면 복사와 셔플 비용이 추가된다. 난수는 UnityEngine.Random을 사용하므로 맵 시드만으로 덱 순서까지 재현된다고 볼 수 없다.

### 면접 질문 — TryDraw가 false면 뽑은 탄도 취소되는가?

예를 들어 4발을 요청했지만 두 목록에 총 2발뿐이면 결과 목록에 2발을 담은 채 false를 반환한다. [PlayerBulletController](../../Assets/_Scripts/Character/Player/PlayerBulletController.cs)는 DrawStat의 수량을 전달하고, 탄띠는 OnNotEnoughBullets 통지 후 부분 결과를 그대로 사용한다. 슬롯 수가 더 많으면 나머지 슬롯은 비게 된다. 현재 스크립트에서 이 부족 이벤트의 구독자는 확인하지 못했다.

## 슬롯 연출과 조작 가능 시점

탄띠는 이전 슬롯들의 제거 작업을 WhenAll로 기다린다. 새 슬롯은 100ms 간격으로 만들며 각각의 UpdateSlotPosition은 Forget으로 시작한다. 따라서 FillCartridgeSlots 반환과 마지막 슬롯의 이동 완료가 같은 시점이라고 단정할 수 없다. finally에서 CanChangeSlots를 복원한다.

`2b42e49` 기준 덱·장전 경로 구현 완료, 정적 부분 검증. 두 목록이 모두 빈 경우, 리필 직후 연속 입력, 같은 총알의 재장전과 전투 재진입 후 모듈 유지 여부는 실행 확인이 필요하다.
