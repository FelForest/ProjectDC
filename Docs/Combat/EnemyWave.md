# 방 예산에서 적 등장까지

같은 근접 적 두 마리도 방 예산에 따라 다른 수치를 가질 수 있다. [RoomManager](../../Assets/_Scripts/Room/RoomManager.cs)는 웨이브 목록으로 생성기를 구성한다. 방을 준비할 때 적별 설정을 만들고, 실제 위치와 객체는 그룹이 등장할 때 결정한다.

[목차](../README.md) · [방 종류와 예산](../Gameplay/MapGeneration.md) · [턴 진행](TurnSystem.md)

## 현재 GameScene에서 연결한 데이터

[GameScene](../../Assets/Scene/GameScene.unity)의 waves 목록에서 GUID를 따라가면 다음 관계가 나온다.

| 에셋 | 확인한 내용 |
|---|---|
| [WaveData](../../Assets/Data/Wave/WaveData.asset) | 비용 0, 첫 그룹 TurnDelay 0, 근접 적 2개체 |
| [MeleeEnemyData](../../Assets/_Scripts/Character/Enemy/EnemyChildren/MeleeEnemyData.asset) | 캐릭터 설정과 프리팹을 별개로 참조 |
| [Melee](../../Assets/_Scripts/Character/Enemy/EnemyChildren/Melee.asset) | 체력과 추가 스탯 정의 |
| [MeleeEnemy](../../Assets/Prefabs/MeleeEnemy.prefab) | Animator, CapsuleCollider2D, MeleeSelector, 행동 횟수 1 |

이 구성은 하나의 그룹만 사용한다. 아래 다중 그룹 처리는 코드상 지원 범위다.

## 방을 준비할 때

[WaveGenerator](../../Assets/_Scripts/Wave/WaveGenerator.cs)는 방 시드로 System.Random을 만들고 비용이 0 이상이며 예산 이하인 비어 있지 않은 웨이브 중 하나를 고른다. 후보가 없으면 예외를 던진다. 첫 그룹은 1턴이며 이후 그룹부터 1 이상인 TurnDelay를 누적한다.

1. 수량만큼 [EnemySpawnInfo](../../Assets/_Scripts/Wave/EnemySpawnInfo.cs)를 만들어 체력과 추가 스탯 정의를 Copy한다. 강화 대상은 복사한 체력과 IEnhanceable을 구현한 추가 정의다.
2. 그룹별 적 순서를 섞고 전체 적을 모은다. 방 예산에서 웨이브 비용을 뺀 값을 [BudgetDistributor](../../Assets/_Scripts/Wave/BudgetDistributor.cs)에 전달한다.
3. 분배한 몫에서 실제 사용량만 차감한다. 분배가 진전되지 않으면 남은 예산으로 개별 강화를 시도하고, 여전히 소비되지 않으면 반복을 멈춘다. 잔액은 Wave에 보존한다.

복사 경계가 있으므로 개체별 강화 요청이 공유 SO의 기본 수치를 직접 수정하지 않는다. 같은 예산을 두 개체에 똑같이 나눈다고 가정할 수는 없다.

## 언제 다음 그룹이 등장하는가?

[EnemyManager.SpawnForTurn](../../Assets/_Scripts/Manager/EnemyManager.cs)의 대기 조건이다.

```csharp
if (currentTurn < group.SpawnTurn && living.Count > 0)
{
    return;
}
```

예를 들어 예정 턴이 1·4·7이고 첫 그룹이 1턴에 전멸했다면 다음 호출인 2턴에 두 번째 그룹이 등장할 수 있다. 세 번째 예정 턴은 7로 유지된다. 한 호출에서 한 그룹만 처리한다. 생존자가 0이어도 미등장 그룹이 남아 있으면 IsAllDefeated는 거짓이다.

## 위치 추첨과 실패

[EnemySpawner](../../Assets/_Scripts/Character/Enemy/EnemySpawner.cs)는 별도로 생성한 방 시드 난수를 받아 영역 하단의 x를 뽑는다. 영역 포함 여부와 발 위치보다 반지름만큼 위에 둔 원의 장애물 충돌을 확인한다. 씬 값은 반지름 0.5, 최대 10회, 영역 확장량 (0, 0)이다. 시드가 같아도 물리 장애물 구성이 달라지면 선택 결과가 달라질 수 있다.

**그룹 중간에 위치 탐색이 실패하면?** 개체별로 즉시 Spawn하고 실패 시 예외를 던진다. 그룹 인덱스는 전체 생성 성공 후 증가한다. 첫 그룹 실패는 [입장 정리](BattleLifecycle.md)로 이어지지만 후속 턴에는 같은 동기 입장 예외 처리가 없다. 일부 생성 후 실패에 대한 재시도와 중복 여부는 재현이 필요하다.

`f6b646a`, `7edb3c7`의 변경과 `2b42e49` 에셋을 정적으로 대조했다. 구현 완료, 부분 검증이다. 동일 시드 반복, 다중 그룹 조기 등장과 장애물 포화는 플레이 모드 미검증이다.
