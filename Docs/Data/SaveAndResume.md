# 모험을 저장하고 같은 방으로 돌아오기

보상 컴포넌트가 연결된 구성에서 총알 보상이 표시된 상태로 타이틀로 나갔다가 이어하기를 누르면 어떤 상품을 보여줘야 할까? 현재 코드는 제시한 총알 ID와 가격을 저장한다. 다시 들어올 때는 새 상품을 뽑는 절차를 거치지 않는다.

[목차](../README.md) · [시작 시 저장 읽기](../Architecture/GameInitialization.md) · [씬 전환](../Architecture/SceneTransition.md)

> **현재 씬의 제약** — [GameScene](../../Assets/Scene/GameScene.unity)에서 BattleRoomView.rewards와 GameSceneController의 rewardManager, rewardSystem은 모두 미연결이다. [현재 전투 종료 경로](../Combat/BattleLifecycle.md)에서는 즉시 방을 완료한다. 아래 Reward 이벤트와 복원 설명은 연결이 갖춰졌을 때의 코드 경로다. 현 구성에서 Reward 저장을 불러오면 RestoreReward의 참조 검사에서 실패한다.

## 체크포인트를 만드는 사건

[GameSceneController](../../Assets/_Scripts/Scene/GameSceneController.cs)는 준비 단계에서 이전 구독을 해제하고 맵과 보상 이벤트를 연결한다. 파괴 시 해제한다. [GameManager](../../Assets/_Scripts/Manager/GameManager.cs)의 SaveAndExit는 이 시점들 이후의 변경을 추가 저장하지 않는다.

| 시점 | 저장 지점 | 이어하기에서 수행할 일 |
|---|---|---|
| 새 모험 StartRun | Map, Revision 0 | 플레이어와 맵 초기화 |
| [MapManager](../../Assets/_Scripts/Map/MapManager.cs)의 OnBattleEntered | Battle | CurrentRoomId로 RestoreRoom 호출 |
| [RewardSystem](../../Assets/_Scripts/System/RewardSystem.cs)의 OnBulletRewardPresented | Reward | ID로 BulletData 조회 후 가격 복원 |
| 방 완료 후 OnMapProgressUpdated | Map | 방문 기록을 반영한 맵으로 재개 |

[RunSaveData](../../Assets/_Scripts/SaveData/RunSaveData.cs)에 현재 적 체력, 턴 번호, 비행 중인 발사체 상태는 없다. Battle은 방 단위 재진입이다. 전투 중단 프레임부터 재생하는 기능으로 설명하면 복원 범위를 과장하게 된다.

## 런타임 객체에서 저장 데이터로

[RunDataFactory](../../Assets/_Scripts/SaveData/RunDataFactory.cs)의 CreateSnapshot은 새 객체를 만든다. 기존 RunId와 시드·맵 ID·난이도를 유지하고 Revision을 하나 올린다. 방문 목록은 복사하고 플레이어 체력·화폐·소유 총알·인벤토리 모듈은 런타임 상태에서 다시 수집한다.

총알마다 슬롯 수에 맞춘 배열을 만들고 같은 인덱스에 모듈 ID를 기록한다. 빈 슬롯을 건너뛰어도 이후 모듈의 위치는 유지된다. 데이터베이스와 저장 ID의 호환성이 중요해지는 지점이다.

## 파일 교체와 실패 경계

[SaveManager](../../Assets/_Scripts/Manager/SaveManager.cs)는 [버전과 파일명 상수](../../Assets/_Scripts/General/Constants.cs)를 사용한다. 현재 버전은 1이며 위치는 Application.persistentDataPath 아래 Save/CurrentRun.json이다.

1. SaveRun은 버전, 런 ID, 열거형, 목록, 양수 체력과 음수가 아닌 화폐 등을 확인한다.
2. JSON 직렬화 후 같은 경로에 .tmp를 붙인 파일에 동기 기록한다. 기존 파일이 있으면 File.Replace, 첫 저장이면 File.Move를 사용한다. 별도 백업은 생성하지 않는다.
3. 파일 작업이 실패하면 false를 반환한다. GameManager는 성공한 경우에만 RunData를 새 스냅샷으로 바꾼다. 새 모험 시작은 저장 실패 시 중단된다. 진행 중 저장 실패는 로그를 남기며 이미 바뀐 플레이 상태를 되돌리지는 않는다.
4. 시작 시 File.ReadAllTextAsync로 읽고 역직렬화 후 다시 검사한다. 파일이 없거나 데이터가 유효하지 않으면 이어하기에 사용할 값이 없다.

## 총알 보상 복원 경로

```mermaid
sequenceDiagram
    participant B as BattleRoomView
    participant R as RewardSystem
    participant C as GameSceneController
    participant G as GameManager
    B->>R: SetReward
    R->>R: SetBulletReward
    R-->>C: OnBulletRewardPresented
    C->>G: SaveRun(snapshot)
    Note over C,G: 이후 이어하기로 GameScene 재진입
    C->>C: RestoreReward 및 데이터 조회
    C->>C: mapManager.RestoreRoom(restoreReward = true)
    C->>R: SetBulletReward
```

[BattleRoomView](../../Assets/_Scripts/Room/BattleRoomView.cs)가 호출하는 SetReward는 현재 테스트 ID 101과 가격 10을 사용한다. 복원 시 호출하는 SetBulletReward는 상품만 설정하고 제시 이벤트를 발행하지 않는다. 따라서 이 호출 자체로 같은 보상 저장 이벤트가 반복되지 않는다. 실제 구매와 종료가 겹치는 경우의 중복 지급 방지는 따로 확인해야 한다.

### 면접 질문 — 저장 검사를 통과하면 항상 복원되는가?

모듈 보상만 있는 경우가 반례다. CreateSnapshot과 IsValidRun은 비어 있지 않은 RewardModuleIds만 있어도 보상 조건을 충족한다. 반면 RestoreReward는 총알 ID와 양수 가격을 모두 요구해 예외를 던진다. Assets의 C#에서 SetModuleReward 직접 호출은 찾지 못했다. 현재 총알 경로에서 재현한 장애가 아니라 모듈 보상 연결 시 확인해야 할 잠재적 불일치다.

## 검증 기록

저장과 총알 복원 코드는 구현되어 있으나 씬 연결은 미완성, 모듈 보상 복원은 미완성이다. `ca51a2b`, `5f19517`의 변경 이력과 `2b42e49` 소스를 정적으로 대조한 부분 검증이다. 런 파일은 변경하지 않았다.

플레이 모드에서는 각 저장 지점에서 종료 후 재시작해 RunId, Revision, 방 ID, 화폐, 슬롯 순서와 상품 가격을 대조한다. 저장 실패, 버전 불일치, 모듈만 있는 보상은 별도 테스트 데이터에서 검증해야 한다.
