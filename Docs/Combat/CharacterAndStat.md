# 같은 설정에서 생성된 적의 체력이 독립적인 이유

[근접 적 설정](../../Assets/_Scripts/Character/Enemy/EnemyChildren/Melee.asset)은 기본 체력 10, 공격력 5, 사거리 3, 이동 거리 3, 이동 속도 5를 정의한다. 한 적이 피해를 받아도 다음에 생성할 적의 시작 체력은 변하지 않아야 한다. 이를 위해 원본 정의, 웨이브별 강화 수치, 현재 체력을 서로 다른 객체에 둔다.

[목차](../README.md) · [웨이브 예산](EnemyWave.md) · [프리팹 재사용](EnemyPooling.md)

## 누가 스탯을 만드는가?

| 구간 | 소유하는 값 | 수명 |
|---|---|---|
| CharacterData | 기본 체력과 추가 스탯 정의 | 공유 에셋 |
| [EnemySpawnInfo](../../Assets/_Scripts/Wave/EnemySpawnInfo.cs) | 복사한 정의와 강화 대상 | 웨이브의 개별 등장 정보 |
| [Enemy.Setup](../../Assets/_Scripts/Character/Enemy/Enemy.cs) | 해당 정의에서 만든 새 StatContainer | 생성 또는 재대여 이후 |
| [PlayerObject.Setup](../../Assets/_Scripts/Character/Player/PlayerObject.cs) | 기존 player.Stat 참조 | 연결한 플레이어와 공유 |

씬에 보이는 객체가 모두 스탯을 새로 생성하면 플레이어의 기존 체력과 표시 객체의 체력이 달라질 수 있다. 현재 PlayerObject는 플레이어가 가진 컨테이너를 전달한다. 적은 새 등장 정보에 맞게 컨테이너를 교체한다.

## 타입을 키로 쓰는 조회 규칙

[StatContainer](../../Assets/_Scripts/Character/StatContainer.cs)는 Dictionary<Type, StatBase>에 체력을 먼저 넣고 추가 정의마다 CreateStat을 호출한다. null 정의는 건너뛴다. 아래는 중복 시 동작이다.

```csharp
if (!stats.TryAdd(stat.GetType(), stat))
{
    Debug.LogWarning($"중복 스탯은 첫 설정만 사용합니다. {stat.GetType().Name}");
}
```

키는 생성된 객체의 구체 타입이다. 같은 타입 두 개를 별도 슬롯으로 유지할 수 없다. 필수 HealthStat은 GetStat으로 조회하며 키가 없으면 인덱서에서 예외가 발생한다. [이동 컴포넌트](../../Assets/_Scripts/Character/Enemy/EnemyMovement.cs)는 TryGetStat으로 이동 스탯을 다시 캐싱한다.

### 면접 질문 — 컨테이너를 바꾸기만 하면 이전 캐릭터와의 연결이 모두 끊기는가?

[Character.SetupCharacter](../../Assets/_Scripts/Character/Character.cs)는 이전 HealthStat.OnDeath에서 OnDead를 먼저 제거한다. 이후 Data와 Stat을 바꾸고 새 사망 이벤트를 구독한 다음 연결된 체력 UI를 초기화한다. OnDestroy에서도 사망 구독을 제거한다. 별도 컴포넌트가 보관한 이전 스탯 참조까지 자동으로 갱신되지는 않으므로 재초기화 지점을 함께 조사해야 한다.

## 체력 변화와 통지 순서

[HealthStat](../../Assets/_Scripts/Character/_StatData/HealthStat.cs)은 양수 피해를 받으면 0 아래로 내려가지 않게 체력을 갱신한다. 사망 여부를 기록한 뒤 OnHealthChanged를 먼저 보내고 사망 시 OnDeath를 호출한다. 죽은 대상에게 추가 피해나 회복을 요청하면 false를 반환한다. 저장 복원용 RestoreHealth는 0 초과, 최대 체력 이하만 허용하며 직접 대입하므로 일반 피해 이벤트를 발생시키지 않는다.

## 검증 범위

`2b42e49` 기준 구현 완료, 부분 검증. 에셋 수치는 강화 전 기본값이다. 두 적의 체력 독립성, 같은 객체 재대여 후 이전 HealthStat의 이벤트 영향, 저장 복원 직후 UI 초기 표시는 플레이 모드에서 확인해야 한다.
