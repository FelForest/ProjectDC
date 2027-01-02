# 근접 적의 이동 후 공격과 타격 프레임

사거리 밖에서 시작한 적이 한 번 이동한 뒤 같은 행동권으로 공격할 수 있는지는 남은 이동 거리에 달려 있다. 행동 선택은 거리와 스탯을 확인하고, 피해 적용은 애니메이션 이벤트를 기다린다.

[목차](../README.md) · [턴 진행](TurnSystem.md) · [사망과 풀 반환](EnemyPooling.md) · [과거 변경 기록](../EnemyAnimationChanges.md)

## 행동권과 재선택

[근접 적 프리팹](../../Assets/Prefabs/MeleeEnemy.prefab)은 actionCount가 1이며 MeleeSelector와 두 행동, AttackDamage를 직렬화한다. [EnemyController](../../Assets/_Scripts/Character/Enemy/EnemyController.cs)는 선택을 [MeleeSelector](../../Assets/_Scripts/Character/Enemy/Behavior/MeleeSelector.cs)에 위임한다. 공격 스탯이 없으면 선택을 종료하고, 사거리 + 0.0001 이내면 공격을 선택한다. 그 밖에서는 이동 가능 여부를 확인한 뒤 사거리를 정지 거리로 전달한다.

[MoveToTargetAction](../../Assets/_Scripts/Character/Enemy/EnemyAction/MoveToTargetAction.cs)은 사거리까지 필요한 거리 gap과 MoveDistance 중 작은 값만큼 이동한다. 실행 결과를 정하는 실제 식이다.

```csharp
return gap >= stat.MoveDistance;
```

| 예시 조건 | 결과 | [Enemy.Act](../../Assets/_Scripts/Character/Enemy/Enemy.cs)의 처리 |
|---|---|---|
| gap 2, 이동 한도 3 | false | 같은 행동권으로 한 번 더 선택 가능 |
| gap 3, 이동 한도 3 | true | 정확히 도달해도 현재 행동권 소모 |
| gap 4, 이동 한도 3 | true | 이동 후 현재 행동권 소모 |
| 이동 스탯이 없거나 속도가 0 이하 | true | 이동 없이 현재 행동권 소모 |

행동권마다 시도는 최대 두 번이다. false를 계속 반환해도 무한히 반복하지 않는다. 선택 결과가 null이면 남은 행동 전체를 종료한다. 표는 현재 코드의 경계값 설명이며 정확히 도달한 경우에 대한 최종 기획 의도는 확인이 필요하다.

[EnemyMovement](../../Assets/_Scripts/Character/Enemy/EnemyMovement.cs)는 Rigidbody2D의 DOMove를 속도 기반 Fixed 업데이트로 실행한다. 트윈 종료 뒤 LastFixedUpdate까지 기다려 다음 거리 판정과 물리 위치 반영 사이에 경계를 둔다. finally에서는 남은 트윈을 중단하고 이동 종료를 알린다.

## 공격 동작과 피해 적용의 시점

[MonsterA 컨트롤러](../../Assets/Animation/Enemy/Monster/A/MonsterA.controller)의 IsAttack은 트리거, Attack은 상태 이름이다. [Attack 클립](../../Assets/Animation/Enemy/Monster/A/Attack.anim)의 Attack 이벤트는 [EnemyAnimationController](../../Assets/_Scripts/Character/Enemy/Animation/EnemyAnimationController.cs)의 동명 메서드로 전달된다.

1. [MeleeAttackAction](../../Assets/_Scripts/Character/Enemy/EnemyAction/MeleeAttackAction.cs)이 OnActionTiming에 지역 함수 ApplyEffects를 구독한다.
2. PlayAttack은 트리거를 설정하고 상태 진입 후 이탈하거나 normalizedTime이 1 이상이 될 때까지 기다린다.
3. 타격 이벤트에서 취소·사망·대상 유효성을 확인하고 applied를 먼저 설정한 뒤 효과 목록을 순서대로 실행한다.
4. 정상 재생 완료 뒤 ApplyEffects를 한 번 더 호출한다. 이미 처리했다면 건너뛴다. finally에서 이벤트 구독을 해제한다.

### 면접 질문 — 이벤트 누락과 상태 전환 실패는 어떻게 다른가?

이벤트만 없으면 재생 완료 후 대체 호출이 가능하다. Animator 또는 상태가 없으면 예외가 발생한다. 상태가 있지만 전환 조건이 충족되지 않으면 진입 대기에 별도 시간 제한이 없다. 전투 취소, 적 사망, 객체 파괴를 연결한 토큰이 대기를 중단할 수 있다. 취소된 await 뒤에는 정상 완료용 대체 호출을 실행하지 않는다.

## 검증 기록

`2b42e49` 기준 근접 행동 구현 완료, 부분 검증이다. 프리팹에서 컨트롤러와 클립까지 GUID를 대조하고 이벤트 함수명을 확인했다. 실제 프레임별 피해 횟수, 이동 한도와 같은 거리, 타격 직전 사망 및 공격 중 씬 전환은 실행 검증이 필요하다.
