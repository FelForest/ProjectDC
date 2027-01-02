# 사망 판정과 적 프리팹 반환 시점

마지막 적이 쓰러지면 승패를 판정할 수 있지만 적의 사망 애니메이션은 아직 끝나지 않았다. 이때 풀에서 같은 객체를 꺼내면 연출 중인 적이 다음 전투의 적으로 바뀔 수 있다. [EnemyManager](../../Assets/_Scripts/Manager/EnemyManager.cs)는 생존자만 관리하고 죽은 적은 자신의 연출 완료 통지로 반환한다.

[목차](../README.md) · [웨이브 데이터](EnemyWave.md) · [전투 종료](BattleLifecycle.md)

## 어떤 객체를 재사용하는가?

[EnemyCreator](../../Assets/_Scripts/Creator/EnemyCreator.cs)는 info.Data.Prefab을 키로 [PoolManager](../../Assets/_Scripts/Manager/PoolManager.cs)에 요청한다. 프리팹은 외형과 행동 구성을 결정하고, 수치는 매번 EnemySpawnInfo로 전달한다. 같은 프리팹을 공유하는 서로 다른 설정이 풀 하나를 쓸 수 있다. 현재 웨이브에서는 한 종류만 확인했다.

```csharp
private readonly Dictionary<Component, Queue<Component>> pools = new();
```

TryGet은 큐에서 파괴된 항목을 건너뛴다. 유효한 첫 항목이 나오면 OnSpawn을 호출한다. Register는 반환 콜백을 등록하며 같은 객체를 다시 등록하지 않는다. 콜백 해제 동작도 별도 사전에 보관해 매니저가 파괴될 때 실행한다.

| 단계 | 첫 생성 | 재사용 |
|---|---|---|
| 확보 | 비활성 PoolRoot 아래 복제, 비활성 설정 후 Register | 큐에서 꺼내 OnSpawn |
| 상태 준비 | 필드 초기값 사용 | 반환 표시와 사망 플래그 초기화, 사망 토큰 재생성, Collider 상태 복구 |
| 공통 설정 | 부모 분리 → 위치와 회전 → Setup(info) → 활성화 | 첫 생성과 동일 |

[GameScene](../../Assets/Scene/GameScene.unity)에서 PoolRoot는 비활성이다. 첫 생성에는 OnSpawn 호출이 없으므로 이 부모의 비활성 상태가 Setup 전 OnEnable 실행을 피하는 데 중요하다.

[Enemy.Setup](../../Assets/_Scripts/Character/Enemy/Enemy.cs)은 새 StatContainer를 만들고 [Character](../../Assets/_Scripts/Character/Character.cs)는 이전 체력의 사망 구독을 해제한 뒤 새 체력에 연결한다. 컴포넌트와 Collider 초기 상태는 최초에 캐싱하며 이동 스탯은 매번 다시 연결한다.

## 풀 반환 경로

```mermaid
sequenceDiagram
    participant E as Enemy
    participant M as EnemyManager
    participant A as EnemyAnimationController
    participant P as PoolManager
    E->>E: 사망 토큰 취소 및 Collider 끄기
    E-->>M: OnDeath
    M->>M: 생존 목록 제거 후 처치와 전멸 통지
    E->>A: PlayDeath
    A-->>E: OnDeathAnimationCompleted
    E-->>P: Release → OnRelease
    P->>E: OnDespawn 및 비활성화
    P->>P: PoolRoot로 이동 후 Enqueue
```

OnDespawn에서 사망 토큰을 취소·폐기하고 버프를 비운다. 비활성화하면 이동·사망 애니메이션·버프 UI 구독이 해제된다. 중도 퇴장 시 EnemyManager.Dispose는 생존자의 사망 구독을 제거한 뒤 바로 Release한다. Release의 isReleased 검사는 동일 대여 기간의 중복 반환을 막는다.

### 면접 질문 — 사망 연출이 끝나지 않으면 누가 회수하는가?

[애니메이션 컨트롤러](../../Assets/_Scripts/Character/Enemy/Animation/EnemyAnimationController.cs)는 Animator 또는 Death 상태가 없으면 즉시 CompleteDeath를 호출한다. 상태가 존재하지만 이벤트만 누락되면 같은 대체 경로가 실행되지 않는다. 이미 생존 목록에서 빠졌기 때문에 전투 Dispose도 해당 객체를 회수하지 않는다. 현재 [Death 클립](../../Assets/Animation/Enemy/Monster/A/Death.anim)에는 CompleteDeath가 있다.

## 검증 범위

`2b42e49` 기준 구현 완료, 정적 부분 검증. 재사용 전후 인스턴스 ID, 다른 체력 데이터 주입, 충돌체 복구, 버프 잔존, 사망 연출 중 방 퇴장을 플레이 모드에서 확인해야 한다. 풀 사용에 따른 프레임 시간과 할당량 개선은 측정하지 않았다.
