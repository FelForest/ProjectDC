# 마지막 발사체가 끝난 뒤 턴을 넘기는 방법

첫 탄이 적에게 닿고 두 번째 탄이 아직 실린더에 있다면 비행 중인 탄은 잠시 0개다. 이 순간 적 턴을 시작하면 남은 탄의 발사와 적 행동이 겹친다. [PlayerObject.Behave](../../Assets/_Scripts/Character/Player/PlayerObject.cs)는 두 완료 조건을 순서대로 기다린다.

```csharp
await cylinder.Fire(token);
await bulletController.WaitForAllBulletsAsync(token);
```

[목차](../README.md) · [전투 생명주기](BattleLifecycle.md) · [턴 종료 버튼이 연결된 씬](../../Assets/Scene/GameScene.unity)

## 입력부터 다음 리필까지

| 구간 | 진행 조건과 변경되는 상태 |
|---|---|
| 첫 진입 | [TurnManager](../../Assets/_Scripts/Manager/TurnManager.cs)의 TurnCount는 1이다. BeginBattle에서 전투 토큰을 보관하고 더미를 재설정한다. BeginTurn에서 턴 번호를 알리고 탄띠가 있으면 리필을 기다린다. |
| 턴 종료 입력 | [BattleManager](../../Assets/_Scripts/Manager/BattleManager.cs)는 started이고 running과 IsBattleOver가 모두 거짓일 때만 실행한다. 리필·행동 중 추가 요청은 큐에 쌓지 않는다. |
| 플레이어 행동 | IsPlayerActing을 설정하고 Behave를 기다린다. 취소나 예외 시에도 finally에서 표시를 내린다. |
| 적 행동 | 전멸이면 즉시 반환한다. 생존자가 있으면 BeforeAct → Act → AfterAct 순으로 각 단계의 전체 완료를 기다린다. |
| 다음 턴 | TurnCount 증가 → SpawnForTurn → 턴 번호 통지 → 리필 순이다. 생존자가 없고 다음 그룹이 남았다면 적 행동 없이 이 단계로 진행한다. |

기획의 Pre/Main/Post와 비교하면 현재 RunTurn에서 세 단계가 명시된 대상은 적이다. 플레이어에게 같은 세 메서드가 호출된다고 간주하지 않는다.

## 발사체의 완료를 모으는 과정

[실린더](../../Assets/_Scripts/Cylinder/Cylinder.cs)는 회전과 챔버 발사, 비우기를 진행한다. PlayerObject.Fire는 발사체를 설정하고 Fire 호출 후 [PlayerBulletController](../../Assets/_Scripts/Character/Player/PlayerBulletController.cs)에 등록한다. HashSet.Add가 성공한 경우에만 OnCompleted를 구독한다.

[발사체](../../Assets/_Scripts/Bullet/BulletObject/ShootingBullet/ShootingBulletObject.cs)는 NotifyCompleted에서 inFlight를 내리고 이벤트를 보낸다. OnDespawn에서도 이 경로를 거친다. 컨트롤러는 구독을 끊고 집합에서 제거한다.

- 실린더 완료 시 집합이 비었으면 대기하지 않는다.
- 남은 탄이 있으면 UniTaskCompletionSource를 만들고 마지막 제거가 성공할 때 TrySetResult를 호출한다.
- 외부 취소는 대기를 끝내며 finally가 대기 객체 참조를 지운다. 실제 남은 탄 회수는 전투 정리의 ClearProjectiles에서 구독을 끊고 Release하는 별도 작업이다.

### 면접 질문 — 마지막 적이 발사 중 사망하면 즉시 전투를 취소하는가?

Victory는 IsPlayerActing이 참이면 종료를 보류한다. 발사와 남은 탄 대기가 끝나면 RunTurn이 전멸을 확인해 적 행동 없이 반환하고, BattleManager.Run이 다시 검사해 Finish(true)를 호출한다. 플레이어 사망은 이 보류 조건을 거치지 않는다. running은 전체 단계의 입력 차단에, IsPlayerActing은 승리 시점 판단에 사용한다.

## 적이 행동 도중 사라지는 경우

[EnemyManager.RunPhase](../../Assets/_Scripts/Manager/EnemyManager.cs)는 각 단계에서 living.ToArray()를 순회한다. 턴 시작 효과로 목록이 바뀌어도 순회 원본은 유지되며 사망한 객체는 제외한다. 작업을 모아 UniTask.WhenAll로 기다린다. 여러 행동이 시간상 겹칠 수 있지만 별도 작업 스레드를 생성하는 코드는 없다. 생존자 수 n에 대해 배열과 작업 목록에 O(n) 임시 공간이 필요하다.

## 검증 범위

`41944eb`의 발사체 회수 변경과 `2b42e49` 코드를 대조했다. 구현 완료, 정적 부분 검증이다. 플레이 모드에서 연속 발사 사이의 순간적인 0발, 마지막 탄 비행 중 전멸, 리필 중 연타 및 중도 퇴장을 각각 재현해야 한다. Fire 호출과 등록 사이에 동기 완료가 가능한지도 확인 대상이다.
