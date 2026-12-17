# 전투방의 생성과 종료

## 진입점

`RoomManager.TryEnterRoom(RoomInfo)`는 일반 전투, 정예, 보스를 `BattleRoom`으로 생성한다. 다른 방 구현은 기존 `TryEnterRoom(RoomBase)`를 통해 입장할 수 있다. 방 하나가 활성 상태인 동안 중복 입장은 거절한다.

1. `BattleRoom.Enter()`가 전투를 요청한다.
2. `RoomManager`가 씬에 연결된 `BattleRoomView.Open()`을 호출한다.
3. `BattleRoomView`가 전투마다 `BattleManager`를 하나 생성한다. 생성자에서 `EnemyManager`와 `TurnManager`를 만든다.
4. 활성화된 스포너가 있으면 스폰하고, 없으면 씬에 지정된 적 원본을 복제한다. 적이 없으면 입장을 취소한다.
5. 전투 시작 시 플레이어의 기존 총알 인스턴스를 유지하면서 더미를 섞고 카트리지를 채운다.

## 한 턴

`BattleRoomView.TurnEnd()` → `BattleManager.TurnEnd()` → `TurnManager.RunTurn()`

리필 또는 행동 중 추가 입력은 무시한다. 플레이어 발사와 실린더 비우기 이후 적의 행동 전 처리, 행동, 행동 후 처리를 차례로 기다린다. 각 단계에서는 살아 있는 적들의 작업을 함께 기다린다. 이후 턴 수를 증가시키고 리필한다.

## 종료와 퇴장

- 적 전멸 또는 플레이어 사망 시 전투 토큰을 취소한다. 이전 전투의 발사체는 피해를 줄 수 없다.
- 승리하면 연결된 `RewardSystem`의 선택 또는 건너뛰기를 기다린다. 보상 UI가 없는 씬에서는 즉시 방을 완료한다.
- 패배하거나 도중에 퇴장하면 방 완료 이벤트를 보내지 않는다.
- 방 완료와 퇴장은 분리되어 있다. 다음 방으로 전환하는 쪽에서 `RoomManager.ExitRoom()`을 호출하면 구독 해제, 적 제거, 탄띠와 실린더 초기화, 전투 객체 정리가 이루어진다. 플레이어의 체력과 총알 개조 상태는 유지한다.

## 씬 설정

`GameScene`은 단독 전투 테스트를 위해 RoomManager의 Enter Battle On Start를 켜 두었다. 맵에서 입장을 제어하는 씬에서는 끄고 선택한 방 정보를 전달한다. 씬에 직접 배치한 적 원본은 비활성 상태로 둔다. 턴 종료 버튼은 BattleRoomView의 TurnEnd에 연결한다.

`DevScene`은 경로 확인용으로 유지한다. 전투별 적 예산과 웨이브 구성은 이 연결에 포함되지 않는다.
