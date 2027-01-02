# 워크벤치에서 바꾼 모듈이 다음 발사에 반영되는 과정

보유 총알을 선택하고 화염 모듈을 끼우면 어느 객체가 바뀌어야 할까? 워크벤치는 [BattlePile](../../Assets/_Scripts/Battle/BattlePile.cs)의 PlayerPile에 들어 있는 Bullet을 선택한다. 편집 슬롯은 이 참조를 그대로 받는다. 따라서 모듈 변경을 확정하는 별도 복사 단계가 없다.

[목차](../README.md) · [총알 소유권](BulletAndDeck.md) · [화염 효과](../Combat/EffectAndBuff.md)

## 초기화와 선택

[WorkbenchManager](../../Assets/_Scripts/Manager/WorkbenchManager.cs)의 Start는 편집 슬롯, 정보 화면, 총알 목록 순으로 초기화한다. [BulletInventory](../../Assets/_Scripts/UI/Workbench/BulletInventory.cs)는 이전 더미의 이벤트를 해제하고 현재 플레이어의 OnPlayerBulletChanged에 연결한다. 목록을 다시 만들 때 총알 객체는 유지하고 표시 슬롯을 다시 만든다.

[BulletInventorySlot](../../Assets/_Scripts/UI/Workbench/BulletInventorySlot.cs)의 클릭은 [ModifiableManager.Setup](../../Assets/_Scripts/UI/Workbench/ModifiableManager.cs)에 선택한 총알을 전달한다. 기존 모듈 슬롯을 숨기고 선택한 총알의 Modules.Count만큼 내용을 채운다. Init에서 각 슬롯에 인덱스를 부여하고 OnChangeModule에 편집 대상의 ChangeModule을 연결해 둔다.

## 한 번의 드롭으로 변경되는 두 위치

[ItemDragHandler](../../Assets/_Scripts/_Component/ItemDragHandler.cs)는 드래그 중 아이콘의 부모와 위치를 바꾼다. 데이터 이동은 드롭을 받는 컴포넌트가 담당한다.

| 입력 | 적용 순서 |
|---|---|
| 보관함 → 빈 [편집 슬롯](../../Assets/_Scripts/UI/Workbench/ModifiableModuleSlot.cs) | 원본 슬롯과 모듈 확인 → 대상 표시 변경 → OnChangeModule → 총알 변경 → ModuleManager 목록에서 제거 → 원본 슬롯 비우기 |
| 편집 슬롯 → [모듈 보관함](../../Assets/_Scripts/Module/ModuleInventory.cs) | ModuleManager에 추가 → 편집 슬롯에 null 전달 → 보관함 표시 전체 재생성 |
| 보관함 → 이미 찬 슬롯 | 즉시 반환한다. 직접 교환하려면 별도 동작이 필요하다. |

[ModifiableBulletSlot](../../Assets/_Scripts/UI/Workbench/ModifiableBulletSlot.cs)은 SetModule 후 자신의 표시를 갱신한다. [Bullet](../../Assets/_Scripts/Bullet/Bullet.cs)의 실제 재구성 과정이다.

```csharp
void Rebuild()
{
    Effects.Clear();
    ResetStat();

    foreach (var module in _modules)
    {
        module?.Apply(this);
    }
}
```

ResetStat은 기본 피해와 관통을 복원한다. [ModuleBase](../../Assets/_Scripts/Module/ModuleBase.cs)는 모듈의 효과 참조를 슬롯 순서로 추가한다. 한 슬롯을 해제하면 남은 모듈만으로 목록을 재구성한다. 슬롯 수 s와 남은 전체 효과 수 e에 대해 기본 구현의 순회 비용은 O(s + e)다. 공유되는 Effect에 개별 총알의 가변 상태를 보관하지 않아야 하는 이유다.

## 저장과 실패 경계

[ModuleManager](../../Assets/_Scripts/Manager/ModuleManager.cs)는 인벤토리 모듈을 보유한다. [RunDataFactory](../../Assets/_Scripts/SaveData/RunDataFactory.cs)는 보관함 ID 목록과 총알별 슬롯 ID 배열을 따로 만든다. 드롭 처리에 저장 호출은 없다. 이후 체크포인트에 도달하기 전 재시작하면 편집 내용이 유지된다고 보장할 수 없다.

**면접 질문 — 장착과 인벤토리 제거가 함께 성공하는가?** 현재 순차 처리이며 RemoveModule의 bool 결과를 검사하지 않는다. 표시가 오래된 경우 원본 목록에 없는 모듈을 장착할 가능성이 있다. Init을 다시 호출할 경우 OnChangeModule 중복 구독도 점검해야 한다. 두 항목 모두 정적 검토에서 발견한 위험이다.

## 실제 연결과 검증

[GameScene](../../Assets/Scene/GameScene.unity)의 Workbench는 비활성이고 편집용 슬롯 참조는 3개다. 더 많은 슬롯을 가진 총알에 대한 배열 경계 검사가 Setup에 없다. [RoomFactory](../../Assets/_Scripts/Room/RoomFactory.cs)에도 전용 방 등록은 확인되지 않았다. 편집 코드와 별개로 정상 진행 중 진입 경로는 미확인이다. Undo/Redo, 비용 차감, 등급 제한은 구현 성과에서 제외한다.

`50b16dd`의 통합 기록과 `2b42e49` 소스·씬을 부분 검증했다. 실행 시 장착 전후 보관 수량과 슬롯 ID, 재선택 후 표시, 해제 후 효과 목록, 저장 후 복원을 함께 대조해야 한다.
