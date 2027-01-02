# 화염 모듈의 3스택은 언제 피해가 되는가?

[FlameModule](../../Assets/Data/Module/FlameModule.asset)은 Burn을 3스택 부여하도록 설정하지만 연결된 [Flame](../../Assets/Data/Buff/Flame.asset)의 Damage.damage는 0이다. 그래도 적 행동 전 피해가 발생할 수 있다. 버프 실행에서는 현재 스택을 받는 Execute 오버로드를 호출하기 때문이다.

[목차](../README.md) · [스탯과 체력](CharacterAndStat.md) · [버프 변경 기록](../BuffChanges.md)

## 명중 시점과 행동 전 시점

1. [Bullet.Rebuild](../../Assets/_Scripts/Bullet/Bullet.cs)는 효과 목록을 비우고 기본 스탯을 복원한 뒤 슬롯 순으로 [ModuleBase.Apply](../../Assets/_Scripts/Module/ModuleBase.cs)를 호출한다. 효과 객체는 데이터의 참조를 추가한다.
2. [발사체](../../Assets/_Scripts/Bullet/BulletObject/ShootingBullet/ShootingBulletObject.cs)는 비행 중이고 전투가 취소되지 않았을 때 대상, 소유자, Bullet.Effects를 [EffectContext](../../Assets/_Scripts/Effect/EffectContext.cs)에 담아 전달한다.
3. [Character.ApplyEffect](../../Assets/_Scripts/Character/Character.cs)가 효과를 순차 실행한다. [Burn](../../Assets/_Scripts/Effect/BulletEffects/Burn.cs)은 유효한 데이터와 양수 스택이 있고 대상이 Enemy인 경우에만 새 BuffBase를 전달한다.
4. [BuffController](../../Assets/_Scripts/Buff/BuffController.cs)는 Timing으로 목록을 정하고 동일한 BuffData가 있으면 기존 Stack에 더한다. 같은 이름의 별도 에셋은 합쳐지지 않는다.
5. 적 BeforeAct에서 [BuffBase](../../Assets/_Scripts/Buff/BuffBase.cs)가 현재 Stack으로 효과를 실행한 다음 감소량을 적용한다. 0이 되면 컨트롤러가 제거하고 알린다.

## 어떤 수치가 피해량인가?

| 호출 | 실제 수치 |
|---|---|
| [Damage](../../Assets/_Scripts/Effect/BulletEffects/Damage.cs).Execute(target, instigator) | 설정된 고정 damage |
| 같은 클래스의 Execute(target, int stack) | 전달받은 현재 스택 |
| [AttackDamage](../../Assets/_Scripts/Character/Enemy/EnemyAction/AttackDamage.cs).Execute(target, instigator) | 타격 시점 적의 AttackStat.AttackDamage |

세 경우 모두 IDamageable.TryTakeDamage를 사용한다. Character의 CalculateDamage 경로는 현재 입력값을 그대로 돌려받는다. 음수는 회복으로 처리한다. [Effect](../../Assets/_Scripts/Effect/Effect.cs)의 기본 스택 오버로드는 비어 있어 일반 오버로드만 구현한 효과를 버프에 넣으면 해당 호출은 아무 일도 하지 않는다.

## 스택 변화 예시

다른 피해나 재적용 없이 대상이 생존할 때의 코드상 예상값이다. Flame의 Timing은 Before, 실행당 감소량은 1이다.

| 적 행동 전 | 실행 전 스택 | 피해 | 실행 후 |
|---|---:|---:|---|
| 첫 번째 | 3 | 3 | 2 |
| 두 번째 | 2 | 2 | 1 |
| 세 번째 | 1 | 1 | 0, 제거 |

첫 실행 후 동일 화염을 3스택 더하면 다음 실행은 5스택으로 시작한다. 감소량 0은 실행만으로 소진되지 않는다.

### 면접 질문 — 실행 중에 다른 버프가 추가되면 언제 처리되는가?

목록 복사본을 순회하므로 같은 단계에 새로 추가한 항목은 다음 해당 단계부터 실행한다. 다만 복사본은 객체를 공유한다. 아직 순서가 오지 않은 기존 버프에 합산하면 변경된 스택을 이번 실행에서 볼 수 있다. Before에서 새 After 항목을 추가했다면 이후 After가 시작될 때 목록에 포함될 수 있다.

## 기획과 검증 범위

[기획서](../DeadCylinder_Design.md)의 독립 원소 자원, 별도 Duration, 부여 면역과 실행 면역은 이 화염 경로에서 확인되지 않는다. 현재 구현은 BuffData와 개체별 Stack을 사용한다. [BuffUIController](../../Assets/_Scripts/UI/BuffUIController.cs)는 데이터별 아이콘을 관리하지만 [근접 적 프리팹](../../Assets/Prefabs/MeleeEnemy.prefab)의 buffUIController는 fileID 0이다. 현재 연결만으로 아이콘 갱신을 기대할 수 없다.

`2b42e49` 기준 화염 처리 구현 완료, UI 연결 미완성, 정적 부분 검증. 과거 변경 기록의 빌드 결과는 당시 기준이다. 현재 플레이 모드에서는 화염 장착·명중, 재적용, 행동 전 사망, 풀 재사용 시 스택 잔존을 확인해야 한다.
