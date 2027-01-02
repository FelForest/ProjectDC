# 실린더 회전부터 발사체 회수까지

실린더가 한 바퀴 돌았다고 마지막 탄이 적에게 도달한 것은 아니다. 회전 종료, 챔버 비우기, 발사체 완료를 분리하면 어떤 신호로 다음 턴을 시작할 수 있는지 판단할 수 있다.

[목차](../README.md) · [장전과 덱](BulletAndDeck.md) · [턴 완료 대기](../Combat/TurnSystem.md) · [화염 효과](../Combat/EffectAndBuff.md)

## 현재 씬의 발사 순서

[GameScene](../../Assets/Scene/GameScene.unity)의 챔버 참조는 6개다. rotateTime은 0.1, waitTime은 0, emptyTime은 0.1이다. [Cylinder](../../Assets/_Scripts/Cylinder/Cylinder.cs)는 1부터 배열 길이까지 회전하고 아래 식으로 발사할 배열 인덱스를 선택한다.

```csharp
int i = (index + chambers.Length) % (chambers.Length);
var useBullet = chambers[i].Fire();
```

| 회전 목표 | 60° | 120° | 180° | 240° | 300° | 360° |
|---|---:|---:|---:|---:|---:|---:|
| 배열 인덱스 | 1 | 2 | 3 | 4 | 5 | 0 |

화면상의 슬롯 번호와는 구분해야 한다. 빈 챔버도 회전하지만 반환된 탄이 없으면 OnFire와 Discard를 건너뛴다. OnTurnEnd는 회전 직후에 호출되고 이후 5부터 0까지 역순으로 챔버 표시를 비운다. 실제 적 턴 전환은 PlayerObject.Behave가 발사체까지 기다린 다음이다.

## 충돌과 관통

[PlayerObject](../../Assets/_Scripts/Character/Player/PlayerObject.cs)는 OnFire를 받아 [BulletObjectCreator](../../Assets/_Scripts/Creator/BulletObjectCreator.cs)를 통해 발사체를 확보한다. 생성기는 타입으로 프리팹을 고르고 프리팹별 풀을 사용한다. 탄 데이터 설정 후 소유자와 전투 토큰이 전달된다.

[발사체 프리팹](../../Assets/Prefabs/ShootingBulletObject.prefab)의 충돌체는 Trigger다. [BulletCollision](../../Assets/_Scripts/Bullet/BulletObject/ShootingBullet/BulletCollision.cs)은 관통 횟수의 하한을 1로 둔다. 충돌한 Collider2D에서 IEffectReceiver를 찾으면 잔여 횟수를 먼저 줄이고 OnBulletHit을 호출한다. 마지막 명중은 효과 전달 뒤 OnPenetrationExhausted로 회수를 요청한다.

관통 횟수가 2이면 유효한 트리거 진입 두 번을 처리할 수 있다. 수신자별 중복 기록이 없으므로 서로 다른 적 두 명을 보장하지 않는다. 복수 충돌체나 재진입에 대한 게임 규칙은 추가 확인이 필요하다.

## 빗나간 탄도 턴을 끝낼 수 있는 이유

[ShootingBulletObject](../../Assets/_Scripts/Bullet/BulletObject/ShootingBullet/ShootingBulletObject.cs)의 Update는 다음 중 하나가 참이면 Release를 호출한다.

- 전투 토큰이 취소되었다.
- Time.time이 만료 시각에 도달했다. 코드상 기본 수명은 3초다.
- 발사 시 확보한 카메라가 있고 뷰포트 x가 1보다 커졌다. 다른 방향의 화면 이탈은 이 조건에 포함되지 않는다.

### 면접 질문 — 비활성화와 풀 반환이 모두 발생하면 완료가 두 번 전달되는가?

OnDespawn과 OnDisable이 모두 NotifyCompleted를 사용한다. 이 메서드는 inFlight가 참일 때만 먼저 거짓으로 변경하고 이벤트를 보낸다. 풀 반환에서는 이동도 중단하고 소유자, 토큰, 카메라, 완료 구독과 [기본 클래스](../../Assets/_Scripts/Bullet/BulletObject/BulletObject.cs)의 Bullet 참조를 정리한다. 외부 비활성화만으로 대기는 풀릴 수 있지만 OnDisable 자체가 풀에 등록하는 것은 아니다.

`41944eb`의 변경과 `2b42e49` 소스·씬·프리팹을 대조한 부분 검증이다. 회전과 회수 경로는 구현되어 있다. 빈 챔버를 섞은 발사 순서, 관통 소진, 카메라 누락, 정지 중 만료와 외부 비활성화는 플레이 모드 미검증이다.
