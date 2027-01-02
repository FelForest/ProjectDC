# 전투 승리와 방 완료를 분리한 구조

마지막 적이 죽으면 전투 입력은 끝나지만 보상 선택이 남을 수 있다. 반대로 씬을 떠나면서 전투를 정리할 때는 방을 클리어한 것으로 기록하면 안 된다. DeadCylinder는 전투 결과, 방 완료, 자원 정리를 서로 다른 호출로 처리한다.

[목차](../README.md) · [저장 지점](../Data/SaveAndResume.md) · [이전 전투방 설명](../BattleRoomLifecycle.md) · [종료 변경 이력](../BattleEndChanges.md)

## 입장할 때 만드는 객체

[RoomManager](../../Assets/_Scripts/Room/RoomManager.cs)는 진행 중인 방이 있으면 재입장을 거절한다. 새 방을 InProgress로 설정하고 완료 이벤트를 구독한 뒤 [RoomObject](../../Assets/_Scripts/Room/RoomObject.cs)를 연결한다. 일반 전투 입장은 다음 순서다.

```mermaid
sequenceDiagram
    participant M as RoomManager
    participant V as BattleRoomView
    participant R as BattleRoom
    participant B as BattleManager
    M->>V: Setup(room)
    V->>R: OnBattleRequested 구독
    M->>R: Enter
    R-->>V: OnBattleRequested
    V->>B: 전투 인스턴스 생성
    V->>B: 턴 및 승패 구독, 웨이브 설정
    V->>B: StartBattle
    B->>B: 첫 그룹 생성 후 Begin 실행
```

[BattleRoomView](../../Assets/_Scripts/Room/BattleRoomView.cs)는 씬의 스포너와 탄띠 등을 전달한다. [BattleManager](../../Assets/_Scripts/Manager/BattleManager.cs)는 매번 EnemyManager와 TurnManager를 새로 만들고 기존 플레이어의 Wallet을 참조한다. 적 처치에 따른 재화 추첨은 방 시드에 별도 상수를 XOR한 난수 흐름을 사용한다. 처치 재화와 방 종료 보상은 다른 경로다.

첫 그룹 생성은 비동기 Run을 시작하기 전에 수행한다. 비활성 스포너나 빈 웨이브처럼 입장 중 동기적으로 발생한 예외는 RoomManager가 현재 방을 확인하고 ExitRoom 후 다시 던진다. 이미 시작한 비동기 작업의 실패까지 이 catch가 처리하지는 않는다.

## 세 가지 종료 경로

| 사건 | 전투 처리 | [BattleRoom](../../Assets/_Scripts/Room/BattleRoom.cs)의 상태와 결과 |
|---|---|---|
| 승리 | Finish(true) | Fighting → AwaitingReward. 보상 종료 시 Completed와 Complete 호출 |
| 플레이어 사망 | Finish(false) | Fighting → Defeated. 방 완료를 알리지 않음 |
| 도중 퇴장 | Dispose에서 필요하면 Stop | 종료 결과 이벤트 없이 정리하고 Exit에서 Inactive로 복귀 |

Finish는 IsBattleOver로 중복 호출을 막고 Stop에서 종료 표시, 전투 이벤트 해제, 수명 토큰 취소를 수행한다. 이후 OnBattleEnd, 그 다음 승리 또는 패배 이벤트를 호출한다. 보상 종료에도 별도 상태 검사가 있다.

```csharp
if (_phase != Phase.AwaitingReward)
{
    return;
}

_phase = Phase.Completed;
Complete();
```

방 완료 통지를 받은 RoomManager는 Cleared로 바꾸고 방 ID를 전달한다. [MapManager](../../Assets/_Scripts/Map/MapManager.cs)는 방문 기록을 남기고 ExitRoom을 호출한다. 뷰가 연결을 해제하면서 턴·승패·보상 이벤트 구독을 제거하고 전투를 Dispose한다. 이때 생존 적 반환, 탄띠 초기화, 플레이어 발사체와 실린더 정리가 이루어진다.

## 현재 씬에서 실제로 선택되는 분기

[GameScene](../../Assets/Scene/GameScene.unity)에서 RoomManager.battleView와 턴 종료 버튼의 대상은 모두 fileID 1885852269다. enterBattleOnStart는 0이고 스포너가 연결돼 있다. 이전 문서의 시작 즉시 전투 및 스포너 대체 복제 설명은 현재 구성과 다르다.

**보상 연결은 비어 있다.** BattleRoomView.rewards, GameSceneController.rewardManager와 rewardSystem이 모두 fileID 0이다. Victory에서 다음 분기가 실행되는 구성이다.

```csharp
if (rewards == null)
{
    room.HandleRewardFinished();
    return;
}
```

따라서 이 씬의 직렬화 상태에서는 총알 상품 제시를 거치지 않는다. 보상 저장을 복원하는 별도 경로는 유효한 RewardSystem을 요구한다. 패배 후 화면 전환도 HandleDefeat 자체에서 수행하지 않는다.

## 검증과 면접 질문

**승리와 Dispose를 하나로 합치면 어떤 문제가 생기는가?** 보상을 기다리는 동안에도 전투 입력은 중단해야 한다. 반대로 중도 퇴장에서는 자원을 정리하되 클리어 이벤트를 발생시키면 안 된다. 두 경로에서 공유할 수 있는 부분은 Stop이다.

`2b42e49` 기준 전투 진입·정리 구현 완료, 보상 연결 미완성, 정적 부분 검증이다. 변경 이력은 `7edb3c7`과 `c7d3874`다. 플레이 모드에서 마지막 적 처치, 플레이어 패배, 리필 중 퇴장을 각각 실행하고 방 완료 횟수가 순서대로 1·0·0인지 확인해야 한다.
