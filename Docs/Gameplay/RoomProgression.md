# 다음 방을 미리 준비하고 입장하는 과정

맵에서 두 갈래 중 하나를 고르면 선택되지 않은 방의 웨이브는 더 이상 필요하지 않다. [MapManager](../../Assets/_Scripts/Map/MapManager.cs)는 선택 가능한 ID를 결정하고, [RoomManager](../../Assets/_Scripts/Room/RoomManager.cs)는 다음 후보의 로직 객체를 준비하고 실제 입장한 방 하나를 관리한다.

[목차](../README.md) · [맵 생성](MapGeneration.md) · [전투방](../Combat/BattleLifecycle.md) · [저장과 복원](../Data/SaveAndResume.md)

## 선택 가능 여부와 완료 상태

[MapView](../../Assets/_Scripts/Map/MapView.cs)의 선택 이벤트와 방 완료 이벤트는 MapManager가 활성화될 때 구독하고 비활성화될 때 해제한다. 클릭했더라도 CanEnterRoom에서 현재 상태를 다시 확인한다.

| 상황 | 처리 |
|---|---|
| 맵이나 방 관리자가 없거나 이미 입장 중 | 거절 |
| 방문 목록이 비어 있음 | 첫 방 ID만 허용 |
| 이미 방문한 ID | 거절 |
| 나머지 후보 | 현재 ID에서 연결된 경우에만 허용 |

시작방은 방문만 기록하고 다음 후보를 준비한다. 이 분기에서는 방 인스턴스를 열거나 OnMapProgressUpdated를 보내지 않는다. [RoomFactory](../../Assets/_Scripts/Room/RoomFactory.cs)는 Battle·Elite·Boss에 전투방 생성 함수를, Rest에 CampRoom을 등록한다. 열거형에 있는 모든 방이 플레이 가능한 것은 아니다.

## 한 프레임에 후보 하나를 준비하는 이유

전투방 생성에는 웨이브 결정과 적별 강화가 포함된다. 다음 방을 한꺼번에 준비하면 같은 프레임에 이 작업이 집중된다. `d4850ee`에서 도입한 선행 생성 경로는 작업 시작을 프레임별로 분산한다.

```mermaid
flowchart TD
    A[다음 방 ID 조회] --> B[RoomInfo를 큐에 추가]
    B --> C[NextFrame 후 한 건 꺼내기]
    C --> D[중복 제외 후 생성 결과를 ID별 보관]
    D -->|남은 요청| C
    E[사용자가 방 선택] --> F{준비된 방이 있는가}
    F -->|예| G[기존 객체로 입장]
    F -->|아니요| H[즉시 생성 후 입장 시도]
    G --> I[성공 시 남은 준비 취소]
    H -->|성공| I
    I --> A
```

준비 중에도 선택할 수 있다. Queue는 후보 처리 순서를 유지하고 Dictionary는 선택한 ID를 조회한다. 이는 방 로직을 미리 만드는 처리다. 적 프리팹은 전투 진입 후 스폰 시점에 확보한다. 방 하나를 만드는 비용 자체는 한 프레임에 남는다. 프레임 시간 개선 폭은 측정하지 않았다.

### 면접 질문 — 취소 직후 새 분기의 준비를 시작해도 되는가?

ClearPreparedRooms는 기존 토큰 소스를 지역 변수에 보관하고 필드를 비운 뒤 이전 작업을 취소한다. 작업의 finally는 자신의 소스가 여전히 현재 필드일 때만 필드를 지우고 자신이 받은 소스를 Dispose한다. 취소된 작업이 늦게 정리되어도 다음 준비 작업의 참조를 잃지 않는다.

## 퇴장과 저장의 경계

- 전투방 입장 후 현재 방이 남아 있으면 맵을 닫고 OnBattleEntered를 발행한다. 입장 도중 완료됐다면 맵을 다시 닫지 않는다.
- [야영지 뷰](../../Assets/_Scripts/Room/CampRoomView.cs)는 [CampRoom](../../Assets/_Scripts/Room/CampRoom.cs)의 진입 요청으로 화면을 열고 완료 버튼에서 FinishCamp를 호출한다. [GameScene](../../Assets/Scene/GameScene.unity)에 루트와 버튼 참조가 있다. 이 경로에서 자동 체력 회복은 확인되지 않는다.
- 완료 통지는 방문 기록 → ExitRoom → 맵 열기와 갱신 → OnMapProgressUpdated 순이다. 중도 퇴장은 완료 통지를 대신하지 않는다.
- 복원은 방문 ID의 존재를 확인하고 마지막 방문 위치를 기준으로 한다. 전투방을 복원할 때 CanEnterRoom을 다시 검사한다. 방문 목록 전체의 연속성을 각 간선별로 재검사하는 코드는 RestoreProgress에서 확인되지 않는다.

`825f6fd`, `d4850ee`, `5f19517`의 이력과 `2b42e49` 소스를 정적으로 대조했다. 분기 선택과 야영지 완료는 구현되어 있다. 빠른 선택, 준비 도중 씬 이탈, 보스 완료 후 최종 클리어 처리와 저장 재개는 실행 검증이 필요하다.
