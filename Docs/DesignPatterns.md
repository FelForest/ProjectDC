# DeadCylinder에서 사용한 디자인 패턴

패턴별 호출 경로를 정리했다. 5절은 리팩토링 전 사례다. 현재 실행 흐름은 [시스템별 기술 문서](README.md)에서 확인할 수 있다.

| 진입점 | 패턴 | 코드에서 확인할 책임 |
|---|---|---|
| [Enemy.Act()](#enemy) | Strategy, Command | 행동을 고르는 규칙과 선택한 행동의 실행 |
| [EnemyManager.ReportDeath()](#death) | Observer | 적 사망 통지와 전투 승리 판단 |
| [RoomManager.TryEnterRoom()](#room) | 등록 기반 Factory | 방 종류에 맞는 객체 생성과 초기화 |
| [PlayerObject.Fire()](#fire) | Singleton, Factory | 생성기 접근과 발사체 프리팹 선택 |
| [이전 Character.Awake()](#character) | 과거 Template Method | 캐릭터 공통 초기화 순서와 종류별 확장 단계 |
| [Bullet.SetModule()](#bullet) | 객체 합성, 데이터 주도 설계, Command | 총알 효과 구성과 명중 시 실행 |

<a id="enemy"></a>
## 1. Enemy.Act()에서 근접 적이 이동하고 공격하기

[Enemy.Act()](../Assets/_Scripts/Character/Enemy/Enemy.cs#L148)는 행동권을 관리한다. 한 번의 시도에서 행동을 고르고 실행하는 부분은 다음과 같다.

```csharp
var action = controller.Select(this, target);
if (action == null)
{
    return;
}
if (await action.Execute(this, target, linkedCts.Token))
{
    break;
}
```

**Strategy(전략)** — 첫 줄의 [EnemyController.Select()](../Assets/_Scripts/Character/Enemy/EnemyController.cs)는 `IEnemyBehaviorSelector`에 판단을 위임한다. [근접 적 프리팹](../Assets/Prefabs/MeleeEnemy.prefab)에 설정된 [MeleeSelector.Select()](../Assets/_Scripts/Character/Enemy/Behavior/MeleeSelector.cs)는 공격할 수 있으면 공격을 반환한다. 공격할 수 없고 이동 수단이 있으면 공격 사거리를 정지 거리로 설정하고 이동을 반환한다. 적 종류별로 판단 규칙을 바꿀 때 교체할 대상은 Selector다.

**Command(커맨드)** — 마지막 조건문의 `action`은 실행할 행동을 담은 `IEnemyAction` 객체다. 실행자인 `Enemy`는 [MoveToTargetAction](../Assets/_Scripts/Character/Enemy/EnemyAction/MoveToTargetAction.cs)의 이동 거리 계산이나 [MeleeAttackAction](../Assets/_Scripts/Character/Enemy/EnemyAction/MeleeAttackAction.cs)의 공격 연출을 몰라도 같은 메서드로 실행을 요청한다. 행동 객체를 재사용하며 주체와 대상은 실행할 때 전달한다.

**예시** — 행동권 1개, 공격 사거리 2, 최대 이동 거리 3이고 대상이 정지해 있다고 가정한다.

| 시작 거리 | 첫 선택과 실행 결과 | 같은 행동권에서의 다음 선택 |
|---|---|---|
| 2 | 공격 후 `true` | 종료 |
| 4 | 2만큼 이동 후 `false` | 거리 2에서 다시 선택해 공격 |
| 5 | 3만큼 이동 후 `true` | 사거리에 도달해도 종료 |

거리 4와 5의 차이는 이동 후 반환하는 `gap >= stat.MoveDistance`에서 생긴다. 여기서 `gap`은 사거리까지 필요한 이동량이다. `true`는 행동권 소모를 뜻한다. `false`가 나와도 행동권당 시도는 최대 두 번이며, 선택 결과가 `null`이면 `Act()` 전체가 끝난다.

### 전략과 커맨드를 함께 쓰는 이유

**Strategy**

- **선택 이유** — 적마다 거리와 상황을 판단하는 기준이 다르지만 행동권과 취소 처리 규칙은 공유한다.
- **해결한 문제** — `Enemy.Act()`에서 적 종류를 검사할 필요가 없다. 근접 공격 가능 여부와 이동 선택 조건은 `MeleeSelector` 한 곳에서 결정한다.
- **장점** — 새 행동 선택 규칙을 별도 클래스로 작성하고 프리팹별로 지정할 수 있다.
- **단점** — 어떤 규칙이 실행되는지 확인하려면 프리팹 설정까지 추적해야 한다. `selector`가 비어 있어도 선택 결과가 `null`이므로 정상적인 행동 종료와 구별하기 어렵다.

**Command**

- **선택 이유** — 이동은 위치 변경이 끝날 때까지, 공격은 애니메이션이 끝날 때까지 기다려야 한다.
- **해결한 문제** — `Act()`는 두 작업을 모두 `await action.Execute(...)`로 기다린다. 각 행동이 실행 절차를 맡고 `Act()`는 재선택 여부를 처리한다.
- **장점** — 이동 계산이나 공격 연출을 수정해도 행동권 반복문을 유지할 수 있다.
- **단점** — 지금의 `bool` 반환값만 보면 실행 성공과 행동권 소모를 혼동하기 쉽다. 이동할 수 없을 때도 `true`가 반환되므로 새 행동을 작성할 때 이 규약을 확인해야 한다.

<a id="death"></a>
## 2. EnemyManager.ReportDeath()에서 마지막 적의 사망 알리기

**Observer(옵저버)** — [Enemy.OnDead()](../Assets/_Scripts/Character/Enemy/Enemy.cs)는 자신의 사망을 알린다. [EnemyManager.Spawn()](../Assets/_Scripts/Manager/EnemyManager.cs)는 생성 시 `enemy.OnDeath += ReportDeath`로 구독한다. 같은 파일의 `ReportDeath()`는 생존 목록에서 제거한 뒤 다음 코드를 실행한다.

```csharp
enemy.OnDeath -= ReportDeath;
if (living.Count == 0)
{
    OnAllEnemiesDefeated?.Invoke();
}
```

[BattleManager.StartBattle()](../Assets/_Scripts/Manager/BattleManager.cs)는 `Enemies.OnAllEnemiesDefeated += Victory`로 전멸 통지를 받는다. **전멸을 확인하는 책임은 EnemyManager에, 승리 처리 시점을 결정하는 책임은 BattleManager에 있다.**

예를 들어 플레이어가 발사하는 중에 마지막 적이 죽으면 `Victory()`는 즉시 반환한다. 실린더 회전과 챔버 정리가 끝난 뒤 `Run()`이 적 수를 확인해 `Finish(true)`를 호출한다. 이후 [BattleRoomView](../Assets/_Scripts/Room/BattleRoomView.cs)가 `OnVictory`를 받아 방에 승리 결과를 전달한다.

### Observer로 사망과 승리 처리를 연결한 이유

- **선택 이유** — 적 한 명의 사망, 적 전체의 전멸, 전투 승리는 서로 다른 조건에서 발생한다.
- **해결한 문제** — `Enemy`는 자신의 사망만 알린다. 생존 목록과 플레이어 행동 상태를 각각 알고 있는 객체가 전멸과 승리 시점을 판단한다.
- **장점** — 승리 후 화면 처리를 바꿔도 적의 사망 코드를 수정할 필요가 없다.
- **단점** — 이벤트를 여러 단계 거치므로 승리가 지연된 이유를 찾으려면 `Victory()`와 `Run()`을 함께 봐야 한다. 구독 해제를 빠뜨리면 종료된 전투의 처리기가 다시 호출될 수 있다.

<a id="room"></a>
## 3. RoomManager.TryEnterRoom()에서 방 생성하기

**등록 기반 Factory(팩토리)** — [RoomManager.Awake()](../Assets/_Scripts/Room/RoomManager.cs)는 방 종류와 생성할 클래스를 연결한다.

```csharp
factory.Register<BattleRoom>(RoomType.Battle);
factory.Register<BattleRoom>(RoomType.Elite);
factory.Register<BattleRoom>(RoomType.Boss);
```

[RoomFactory.Register<T>()](../Assets/_Scripts/Room/RoomFactory.cs)는 `() => new T()`를 사전에 저장한다. 실제 생성은 방에 들어갈 때 일어난다.

```csharp
return factory.TryCreate(info, out var room) && TryEnterRoom(room);
```

예를 들어 `info.Type`이 `Elite`라면 팩토리가 등록된 생성 함수를 호출해 `BattleRoom`을 만들고 `room.Setup(info)`로 해당 방 정보를 전달한다. 등록되지 않은 종류라면 생성이 실패하고 입장 단계도 실행되지 않는다.

### 등록 기반 Factory로 방을 만드는 이유

- **선택 이유** — 일반 전투, 정예, 보스는 방 종류가 다르지만 현재 같은 `BattleRoom` 구현을 사용한다.
- **해결한 문제** — 종류별 생성 규칙은 등록부에 모으고 `TryCreate()`에서 `Setup(info)`까지 처리한다. 방에 들어가는 코드는 생성자와 초기화 순서를 몰라도 된다.
- **장점** — 보스 전용 방 클래스가 필요해지면 해당 등록을 교체하고 기존 입장 흐름을 재사용할 수 있다.
- **단점** — 새 `RoomType`을 추가해도 등록 누락을 컴파일러가 잡지 못한다. 누락된 방은 실행 중 `TryCreate()`에서 `false`를 반환하므로 입장 실패 원인을 찾을 때 등록부를 확인해야 한다.

<a id="fire"></a>
## 4. PlayerObject.Fire()에서 총알을 발사체로 표현하기

[PlayerObject.Fire()](../Assets/_Scripts/Character/Player/PlayerObject.cs#L36)에서는 한 줄에 두 패턴이 나타난다.

```csharp
ShootingBulletObject bulletObject = BulletObjectCreator.Instance.CreateBulletObject<ShootingBulletObject>(bullet, bulletPosition.transform);
bulletObject.Setup(this, battleToken);
bulletObject.Fire();
```

- **Singleton(싱글톤)** — `Instance`는 어떤 생성기를 사용하는지 결정한다. [Singleton<T>.Setup()](../Assets/_Scripts/General/Singleton.cs)은 정적 참조를 설정하고, 다른 인스턴스가 이미 등록되어 있으면 중복 오브젝트를 파괴한다.
- **Factory(팩토리)** — `CreateBulletObject<T>()`는 어떤 프리팹을 생성할지 결정한다. [BulletObjectCreator](../Assets/_Scripts/Creator/BulletObjectCreator.cs)는 요청한 타입으로 프리팹을 찾고 풀에서 대여하거나 복제한 뒤 부모, 총알 데이터, 위치를 설정한다. 이후 플레이어가 발사 주체와 전투 취소 토큰을 전달하고 발사한다.

[CartridgeSlot](../Assets/_Scripts/CartridgeBelt/CartridgeSlot.cs)도 같은 생성기에 `CartridgeBulletObject`를 요청한다. 이때 생성하거나 재사용하는 대상은 표현 오브젝트다. [BulletObject.Setup()](../Assets/_Scripts/Bullet/BulletObject/BulletObject.cs)은 전달받은 `Bullet` 참조를 보관한다.

### 발사체 생성에서 Singleton과 Factory가 맡는 책임

**Singleton**

- **선택 이유** — 플레이어, 카트리지, 약실에서 같은 프리팹 목록을 가진 생성기에 접근해야 한다.
- **해결한 문제** — 각 호출자가 생성기 참조를 따로 전달받거나 씬에서 검색하는 절차를 `BulletObjectCreator.Instance`로 통일했다.
- **장점** — 여러 호출 지점이 한 생성기의 설정을 공유하므로 호출자마다 참조를 연결할 작업이 줄어든다.
- **단점** — `Fire()`의 매개변수에는 생성기 의존성이 드러나지 않는다. `Setup()`보다 먼저 호출하면 `Instance`가 비어 있을 수 있고, 단독 테스트에서도 전역 상태를 준비해야 한다.

**Factory**

- **선택 이유** — 같은 `Bullet`을 카트리지, 약실, 발사체에서 서로 다른 프리팹으로 표시한다.
- **해결한 문제** — 타입별 프리팹 조회, 복제, 부모 지정과 데이터 연결을 `CreateBulletObject<T>()` 한 곳에 모았다.
- **장점** — 프리팹 참조를 교체하거나 공통 배치 방식을 바꿀 때 각 호출부를 수정할 필요가 없다.
- **단점** — 요청한 타입이 등록되지 않으면 생성기가 `null`을 반환한다. 현재 `PlayerObject.Fire()`는 바로 `Setup()`을 호출하므로 등록 누락이 발사 시점의 예외로 이어질 수 있다.

<a id="character"></a>
## 5. 캐릭터 초기화의 변경 이력

현재는 [PlayerObject.Setup](../Assets/_Scripts/Character/Player/PlayerObject.cs)과 [Enemy.Setup](../Assets/_Scripts/Character/Enemy/Enemy.cs)이 [Character.SetupCharacter](../Assets/_Scripts/Character/Character.cs)를 호출한다. [스탯 수명과 구독 관리](Combat/CharacterAndStat.md)에서 두 경로를 비교한다. 아래는 과거 설계이며 현재 구현의 패턴 사례에서 제외한다.

### 이전 Character.Awake() 구조

**Template Method(템플릿 메서드)** — `Character.Awake()`는 캐릭터 데이터 검증을 마친 뒤 다음 순서를 고정한다.

```csharp
Stat = GetComponent<StatComponent>();
Stat.Setup(data.Health, data.Stats);

Initialize();
```

마지막 단계인 `Initialize()`가 하위 클래스의 확장 지점이다. 두 클래스 모두 `base.Initialize()`로 사망 이벤트와 체력 UI를 연결한 뒤 각자 필요한 초기화를 수행한다.

| 구현 | 추가로 수행하는 작업 |
|---|---|
| `Player.Initialize()` | 시작 총알 세트를 확인하고 전투용 총알 더미를 준비한다. |
| `Enemy.Initialize()` | 행동 및 애니메이션 컨트롤러를 찾고 이동과 버프 컴포넌트를 준비한다. |

`Enemy.Act()`의 전략 패턴과 비교하면 차이가 보인다. 초기화는 상속받은 클래스가 특정 단계를 재정의하고, 행동 선택은 프리팹에 연결한 별도 객체가 담당한다.

### Template Method로 초기화 순서를 정한 이유

- **선택 이유** — 플레이어와 적 모두 능력치가 준비된 뒤에 각자의 초기화를 진행해야 한다.
- **해결한 문제** — `Character.Awake()`가 데이터 검증과 `Stat.Setup()`을 먼저 실행한다. 덕분에 적은 `Initialize()`에서 준비된 `Stat`을 `Movement.Init()`에 전달할 수 있다.
- **장점** — 공통 검증을 바꿀 때 상위 클래스 한 곳에서 수정할 수 있고, 각 하위 클래스에서 준비 순서를 반복해서 작성할 필요가 없다.
- **단점** — 고정되는 순서는 `Initialize()` 호출까지다. 하위 클래스가 `base.Initialize()`를 빠뜨리면 사망 이벤트와 체력 UI 연결이 누락된다. 이 부분은 작성자가 지켜야 하는 규약이다.

<a id="bullet"></a>
## 6. Bullet.SetModule()에서 구성한 효과를 명중 시 실행하기

**장착할 때 실행할 효과 목록을 만들고, 명중할 때 대상에게 적용한다.** [NormalBullet](../Assets/Bullet/Data/NormalBullet.asset)의 두 슬롯에 [AttackModule](../Assets/Data/Module/AttackModule.asset)과 [FlameModule](../Assets/Data/Module/FlameModule.asset)을 순서대로 장착한다고 가정한다. 수치는 실제 에셋의 설정값이다.

| 시점 | 호출 흐름 | 결과 |
|---|---|---|
| 공격 모듈 장착 | `SetModule(0, …) → Rebuild() → ModuleBase.Apply()` | 효과 목록에 피해량 3의 Damage가 들어간다. |
| 화염 모듈 추가 | `SetModule(1, …) → Rebuild()` | 두 슬롯을 다시 읽어 Damage, Burn 순으로 목록을 만든다. |
| 적에게 명중 | `OnBulletHit → ShootingBulletObject.ApplyEffect() → Character.ApplyEffect()` | 피해량 3으로 피해 처리를 요청한 뒤 화상 3스택 추가를 요청한다. |
| 공격 모듈 제거 | `SetModule(0, null) → Rebuild()` | 이후 사용할 목록에는 Burn만 남는다. |

### 객체 합성(Composition)으로 총알 기능 구성하기

[Bullet.Rebuild()](../Assets/_Scripts/Bullet/Bullet.cs#L73)는 장착 상태가 바뀔 때마다 이전 결과를 지우고 현재 슬롯을 순서대로 읽는다.

```csharp
void Rebuild()
{
    Effects.Clear();
    ResetStat();

    foreach (var module in _modules)
    {
        module?.Apply(this);
    }
}
```

[ModuleBase.Apply()](../Assets/_Scripts/Module/ModuleBase.cs)는 모듈의 효과를 `bullet.Effects`에 추가한다. 여기서 `Apply`는 총알을 구성하는 단계다. 아직 대상에게 피해를 주지 않는다.

- **선택 이유** — 플레이어가 같은 총알의 기능을 슬롯 단위로 바꿀 수 있어야 한다.
- **해결한 문제** — 공격과 화염을 조합할 때마다 전용 총알 클래스를 추가할 필요가 없다. 목록을 다시 만들기 때문에 제거된 모듈의 효과를 개별적으로 찾아 지우는 로직도 필요 없다.
- **장점** — 같은 모듈을 여러 총알에 쓸 수 있고, 현재 슬롯을 보면 효과의 실행 순서를 추적할 수 있다.
- **단점** — 한 슬롯만 바꿔도 모든 슬롯을 다시 읽는다. 같은 효과를 두 번 넣으면 두 번 실행되므로 중복과 순서에 민감한 조합은 별도로 확인해야 한다.

여기서 합성은 객체를 조합하는 설계 원칙이다. 모듈이 같은 인터페이스로 총알을 감싸는 Decorator 구조나, 모듈과 효과를 같은 연산으로 재귀 실행하는 Composite 구조와는 구별된다.

### 데이터 주도 설계로 모듈 정의하기

[ModuleData](../Assets/_Scripts/Module/ModuleData.cs)는 ScriptableObject에 `[SerializeReference, SR]`로 `List<Effect>`를 저장한다.

- **선택 이유** — 효과의 동작과 모듈별 수치 및 조합을 따로 관리해야 한다.
- **해결한 문제** — 피해량만 다른 공격 모듈이나 피해와 화상을 함께 주는 모듈을 기존 효과의 에셋 설정으로 만들 수 있다.
- **장점** — 효과 구현을 공유하면서 Inspector에서 모듈별 수치와 순서를 조정할 수 있다.
- **단점** — `ModuleBase`는 `data.Effects`를 참조하고 총알도 같은 효과 객체를 참조한다. 개별 적의 남은 화상 스택을 여기에 기록하면 다른 사용처와 섞일 수 있다. [Burn.Execute()](../Assets/_Scripts/Effect/BulletEffects/Burn.cs)는 대상에게 추가할 `BuffBase`를 따로 생성한다.

### Command로 명중 효과 실행하기

[Character.ApplyEffect()](../Assets/_Scripts/Character/Character.cs)는 전달받은 목록을 순회한다.

```csharp
foreach (Effects.Effect effect in context.Effects)
{
    effect.Execute(context.Target, context.Instigator);
}
```

[Enemy.Act()](#enemy)는 선택한 행동 하나의 완료를 기다리고, 여기서는 목록의 모든 [Effect](../Assets/_Scripts/Effect/Effect.cs)를 동기적으로 실행한다. 두 호출부 모두 구체적인 작업을 객체의 `Execute()`에 맡긴다.

- **선택 이유** — [Damage](../Assets/_Scripts/Effect/BulletEffects/Damage.cs)는 피해 처리를 요청하고 Burn은 버프를 생성한다. 각 작업에 필요한 대상과 처리 절차가 다르다.
- **해결한 문제** — 발사체와 캐릭터가 효과 종류마다 분기할 필요가 없다. 새 효과도 같은 실행 규약을 따르면 기존 반복문에서 처리된다.
- **장점** — Damage는 공격 모듈 외에 [적 공격](../Assets/_Scripts/Character/Enemy/EnemyAction/Data/Attack.asset)과 [화상 버프](../Assets/Data/Buff/Flame.asset)에서도 재사용한다.
- **단점** — 공통 인자인 `IEffectReceiver`만으로 적용 가능 여부가 보장되지는 않는다. Damage는 `IDamageable`을 요구하고 현재 Burn은 `Enemy`에만 적용된다. 명중해도 일부 효과만 적용될 수 있다.

### 충돌에서 실행까지 연결하는 두 가지 방식

| 방식 | 선택 이유와 해결한 문제 | 장점 | 단점 |
|---|---|---|---|
| Observer | [BulletCollision](../Assets/_Scripts/Bullet/BulletObject/ShootingBullet/BulletCollision.cs)이 명중 대상을 알리고 [ShootingBulletObject](../Assets/_Scripts/Bullet/BulletObject/ShootingBullet/ShootingBulletObject.cs)가 구독한다. 충돌 검사 코드에서 모듈을 해석할 필요가 없다. | 효과 전달 방식을 바꿔도 충돌 검사를 유지할 수 있다. | 구독이 누락되면 충돌해도 효과가 전달되지 않는다. 중복 구독과 해제를 확인해야 한다. |
| Parameter Object | [EffectContext](../Assets/_Scripts/Effect/EffectContext.cs)에 대상, 발사자, 효과 목록을 묶어 전달한다. | 한 번의 명중에 필요한 데이터를 호출부에서 함께 확인할 수 있다. | 목록을 참조로 전달하므로 발사 시점의 효과를 복사해 보존하지 않는다. 실행을 지연할 경우 어느 시점의 목록을 쓸지 확인해야 한다. |

## 구현과 구분할 설계 결정

아래 두 설계의 효과는 도입 전 예상이다.

- **UI의 MVVM**은 향후 복잡한 UI에 적용할 원칙이다. 현재 [BulletInfoView.Show()](../Assets/_Scripts/UI/Workbench/BulletInfoView.cs)는 `bullet.Modules`를 직접 읽는다. [HPUI](../Assets/_Scripts/UI/HPUI.cs)도 체력 변경 이벤트를 직접 구독한다. 두 사례에서 별도의 ViewModel은 확인되지 않는다.
- **EnemyFactory와 Object Pool**은 도입 예정인 구조다. 현재 `EnemyManager.Spawn()`은 `Instantiate`로 생성하고 `Enemy.FinishDeath()`는 `Destroy`로 제거한다.

| 설계 | 도입하려는 이유와 기대 효과 | 단점과 확인할 사항 |
|---|---|---|
| MVVM | 워크벤치에서 모듈을 교체할 때 여러 표시 항목이 함께 바뀐다. ViewModel에 표시 상태 계산을 모으면 화면마다 갱신 규칙을 반복할 필요가 줄어든다. | 표시 대상이 바뀔 때 이전 총알의 이벤트 구독을 정리해야 한다. 단순 아이콘에는 별도 클래스와 연결 코드의 부담이 더 클 수 있다. |
| EnemyFactory와 Object Pool | 웨이브마다 같은 종류의 적을 반복 생성할 때 팩토리가 프리팹별 풀을 선택하면 기존 객체를 재사용할 수 있다. | 대기 객체가 메모리를 차지한다. 재사용 전에 체력, 버프, 사망 시 취소된 토큰 등을 초기화해야 한다. 성능 개선 폭은 동일한 웨이브 조건에서 측정해야 한다. |
