# DeadCylinder — 게임 기획 및 개발 인수인계

기준일: 2026-12-17 (KST)

## 0. 문서의 목적과 신뢰 범위

이 문서는 개발자와 ChatGPT의 누적 설계 논의를 Codex에 전달하기 위한 것이다. 게임 규칙, 설계 의도, 구현 현황을 구분한다. 전체 Unity 프로젝트의 최신 브랜치나 로컬 변경 사항을 검사한 문서는 아니다. 실제 코드와 문서가 다르면 먼저 차이를 확인하고 개발자에게 알려야 한다. 문서의 클래스명은 일부 설계상의 이름이며 실제 이름을 강제로 변경하지 않는다.

## 1. 프로젝트 개요

- 프로젝트명: DeadCylinder (DC).
- Unity 기반 2D 싱글 플레이 턴제 로그라이크 게임.
- 핵심 콘셉트: 리볼버의 총알에 여러 모듈을 장착하여 자신만의 탄환 조합을 만들고, 원소 스택 및 효과의 상호작용을 이용해 전투한다.
- 플레이어는 정해진 위치에서 싸우고, 적은 가로 방향의 전장에서 이동하거나 공격한다. 적끼리 겹칠 수 있는 구성을 고려한다.
- 던전은 Slay the Spire와 유사한 분기형 경로 선택 구조이며 시드 기반으로 절차 생성한다.
- 장기 목표: Steam 출시. 현재 우선 목표: 게임 개발자 취업에 사용할 실제 플레이 가능한 개인 프로젝트 완성.
- 1개월 목표: 핵심 시스템과 최소 플레이 사이클 완성. 2주에 9일, 하루 8시간 기준 약 144시간/4주. 그래픽과 연출은 임시 리소스를 허용한다. 정식 출시나 모든 콘텐츠 완성을 의미하지 않는다.
- 개발 방향: 기존 DC의 플레이어 관련 기능을 최대한 활용하고, 최근 작성한 Enemy 시스템을 이식하는 방안을 우선 검토한다. 실제 호환성과 이식 완료 여부는 미확인이다.

## 2. 핵심 게임 플레이

```text
던전 시작 → 맵 생성 → 방 선택 → 전투 또는 방별 기능
 → 보상 획득 → 총알/모듈 구성 변경 → 다음 방 선택
 → 보스 전투 → 클리어 또는 실패
```

재미의 중심은 총알 자체의 종류만 늘리는 것이 아니라 개발자가 구성한 모듈을 플레이어가 총알에 조합하여 서로 다른 효과를 만들어 내는 것이다. 원소 스택은 단순 피해 상태이상이 아니라 모듈이 조회하거나 소비할 수 있는 전투 자원이다.

## 3. 전투 기획

### 3.1 턴 진행

- BattleManager: 방 단위 전투 초기화, 주요 시스템 연결, 승패 및 종료 처리.
- TurnManager: 일반 C# 객체로 순차적인 턴 흐름 관리.
- 플레이어 턴: 카트리지 리필 연출, 총알 선택 및 장전, 발사, 발사체 처리 완료 대기.
- 적 턴: 적별 행동 선택과 실행, 행동 횟수 소모.
- 각 캐릭터의 턴은 Pre / Main / Post로 구분하는 방향.

| 단계 | 의도 |
|---|---|
| Pre | 원소 효과 발동 및 스택 감소 처리 |
| Main | 캐릭터 행동, 공격, 원소 및 버프 부여 |
| Post | 버프/디버프 지속시간 감소, 만료 해제 |

플레이어 및 적의 세부 턴 경계, 발사 순서, 승패 확인 시점은 실제 구현에 맞춰 확정한다. 사망한 대상이 이후 행동을 수행하지 않도록 처리해야 한다. 버프의 적용 시점과 지속시간 감소 시점은 별개이며, 부여 즉시 적용하는 방안이 논의되었으나 세부 규칙은 미확정이다.

### 3.2 전장

플레이어 공격은 실제 발사체의 충돌로 대상을 결정한다. 적의 일반 공격은 플레이어를 미리 대상으로 지정할 수 있다. 근접 적은 이동 후 사거리 내에서 공격하고, 원거리 적 등은 행동 Selector를 확장하여 구현한다. 별도 속성 직접 공격 시스템은 현재 범위에서 제외한다.

## 4. 총알, 모듈, 실린더, 덱

### 4.1 Bullet / Module

- Bullet은 일반 C# 런타임 데이터 객체로 유지한다. 모듈 슬롯 및 장착 모듈을 소유한다.
- 리볼버는 기본 6발을 장전하는 콘셉트이다.
- Module은 개발자가 조합해 놓은 Effect 목록을 가지고 있으며 플레이어는 Module을 Bullet에 장착한다.
- Module 발동 시점(발사, 명중, 장전 등) 및 조건을 고려한다. 정확한 Trigger 종류와 처리 순서는 미확정이다.
- ModuleData(SO)로 Effect 묶음을 관리하는 방안이 논의되었다. Action이나 Element와도 공유할 수 있지만, 총알 전용 발동 조건까지 공통화하지 않는다. 당장 공통 래퍼를 만들 필요는 없다.
- SO는 설정 데이터이며 공유되는 SO나 내부 Effect에 캐릭터별 런타임 상태를 저장하지 않는다.

### 4.2 데이터와 표현 분리

Bullet 데이터는 동일 인스턴스를 유지하고 각 화면/발사체에서 참조한다. 불필요한 복제는 하지 않는다. 표현 오브젝트의 파괴가 Bullet 데이터 삭제를 의미하지 않는다.

```text
Bullet (모듈 데이터)
 ├─ CartridgeBulletObject : 카트리지 표시
 ├─ ChamberBulletObject   : 실린더 표시
 └─ ShootingBulletObject  : 이동, 충돌, 발사 효과 처리
```

위 이름은 과거 업로드 코드에서 확인한 명칭이다. 실제 최신 프로젝트에서는 이름이나 구조가 다를 수 있다. Bullet 참조를 여러 표현 객체가 공유하더라도 논리적으로 중복 장전/사용되지 않도록 소유권을 관리한다.

### 4.3 BulletDeck / Cartridge / Cylinder

| 시스템 | 책임 |
|---|---|
| BulletDeck | DrawPile, DiscardPile, 필요 시 사용한 총알 회수 및 셔플 |
| Cartridge | 뽑은 총알의 표시, 리필 및 이동 연출 |
| Cylinder | 장전된 총알 보관 및 발사 |
| BulletObject | 실제 발사체 이동, 충돌 감지 및 발동 전달 |
| PlayerTurn | 각 단계의 호출 및 완료 대기 |

- 총알 공급이 부족하면 사용한 총알 덱을 회수하여 보충한다. 기존 덱과 사용 덱을 섞는 정확한 순서는 기존 구현을 확인한다.
- 기존 카트리지는 세로 방향으로 슬롯이 위로 이동하고 아래에서 새 슬롯이 올라오는 방식이었다. 가시 슬롯 최대 10개, 예시 6/10개의 총알이 채워지는 형태를 논의했다. 최종 수치로 고정하지 않는다.
- 리필 시 필요한 슬롯을 먼저 생성하고 함께 이동시키는 연출을 고려했다.
- Fisher-Yates 셔플을 사용한다면 Unity 정수 Random.Range의 상한 제외 규칙을 고려한다. 시드런에서는 런 전용 난수 사용을 검토한다.
- 발사체와 Effect 처리가 끝난 뒤 적 턴으로 넘어가도록 한다. 사용 덱에 넣는 정확한 시점은 미확정이다.

## 5. 워크벤치 및 인벤토리

워크벤치는 플레이어가 보유한 Bullet을 개조하는 창구이며 별도 Bullet 복제본을 소유하는 시스템이 아니다.

- 총알 선택, 모듈 슬롯 표시, 장착/해제, 교환, 모듈 인벤토리 및 장착 제한 확인.
- 기존 버전에서 인벤토리와 드래그 앤 드롭, 장착/해제 기능을 상당 부분 작성했다는 대화 기록이 있다.
- 슬롯 선택 후 교환/해제 버튼을 사용하는 조작 방식도 검토했다. 최종 UI 방식은 확정되지 않았다.
- 워크벤치 이용 비용, 모듈 등급, 슬롯 제한 수치, 이용 가능한 방/시점은 별도 확정 필요.

## 6. Enemy / Character / Stat

### 6.1 적 행동 시스템 (최근 개발분)

- Character는 Player와 Enemy의 공통 기반. 필요한 컴포넌트 존재 보장은 RequireComponent 등을 사용하되 사용하지 않는 컴포넌트를 반드시 캐싱할 필요는 없다.
- EnemyManager는 일반 C# 객체로 적 목록 및 행동 진행을 관리한다. EnemySpawner는 MonoBehaviour.
- EnemyController는 Selector에 행동 결정을 위임한다. SerializeReference 및 SerializeReferenceEditor(SR)로 일반 C# 구현체를 Inspector에서 구성하는 방식.
- MeleeSelector: 공격 가능한 경우 MeleeAttackAction, 아니면 MoveToTargetAction 선택. 이동 정지 거리를 공격 사거리와 연결한다.
- IEnemyAction.Execute(Enemy instigator, Character target, CancellationToken token) → UniTask<bool> 형태가 최근 설계에 사용되었다. true는 행동 횟수 소모, false는 미소모를 의미한다. 실제 최신 시그니처 확인 필요.
- 남은 행동 횟수가 0이거나 행동을 선택하지 못하면 종료. 행동 횟수를 소모하지 않는 행동이 무한 반복되지 않도록 주의.
- 이동 거리와 이동 속도는 MovementStat에서 조회한다. Rigidbody2D 및 DOTween을 사용한 이동을 논의/구현했다.
- 이동 완료 직후 공격 사거리 판정에서 물리 업데이트 타이밍 문제가 발생한 경험이 있다. FixedUpdate 계열 대기를 통한 해결을 논의했으나 최종 코드는 미확인이다.
- 애니메이션 타격 시점은 Animation Event/Notify를 이용한다. Action은 이벤트를 구독하고 완료 후 finally에서 해제하는 구조를 사용했다. Animator Trigger 이름과 State 이름은 별개다.
- 애니메이션이 없거나 이벤트가 누락될 때 행동이 영원히 대기하지 않도록 확인한다. 아트가 없어도 로직을 시험할 수 있는 방향을 선호한다.
- EnemyManager는 적들의 비동기 작업을 UniTask.WhenAll로 기다리는 방식을 사용한다. Unity 메인 스레드에서 실행되는 작업은 실제 멀티스레드 병렬 호출과 다르다.

### 6.2 최근 Stat 설계

```text
StatData (SO)
 └─ List<StatDataBase> → CreateStat()
                          ↓
Stat (MonoBehaviour)
 └─ Dictionary<Type, StatBase>
      ├─ HealthStat
      └─ MovementStat
```

- 일반 C# 런타임 Stat 객체를 캐릭터마다 독립 생성한다.
- StatDataBase가 CreateStat()으로 해당 런타임 타입을 생성한다. Stat은 보관/조회한다.
- TryGetStat<T>()는 선택적 스탯 조회, GetStat<T>()는 필수 스탯 조회 용도로 구분하는 방안을 논의했다.
- HealthStat은 실제 체력 상태, MovementStat은 이동 관련 수치를 관리한다.
- Stat 초기화 이후에 의존 컴포넌트를 사용한다. 재초기화하면 기존에 캐싱한 Stat 참조가 오래된 인스턴스가 될 수 있다.
- CreateStat에서 MonoBehaviour까지 자동 생성하는 방식은 보류. 프리팹이 기능 구성을 담당하는 방향.
- 스탯 SO와 난이도별 데이터 구성은 확장 가능하나 Excel/CSV 임포터나 커스텀 Inspector는 우선순위가 낮다.
- 기존 DC에 신규 Stat 전체를 반드시 이식해야 한다는 결정은 없다. 호환성을 확인해 필요한 부분만 적용한다.

## 7. Effect 및 Receiver

- Effect는 Damage, Heal, Burn, Frozen, AddElementStack 등 실제 게임 상태를 변경하는 동작의 단위이다.
- Action, Module, Element가 Effect 목록을 조합하여 실행한다.
- Effect 실행은 기본적으로 동기 함수로 유지하고, 연출이나 행동 완료 대기는 상위 계층에서 UniTask로 처리한다.
- EffectContext는 효과의 Instigator와 Target을 전달하는 구조. 최신 논의에서는 GameObject 참조 및 Execute(EffectContext) 형태를 고려했다. 과거 코드와 다르므로 실제 시그니처를 확인한다.
- EffectReceiver는 공통 수신 창구로 검토했다. Action에서 직접 Effect를 순차 실행하는 방식도 허용한다. 반드시 큐를 거칠 필요는 없다.
- Damage는 IDamageable을 확인하고 피해량을 전달한다. DamageReceiver는 전달받은 피해를 실제 체력에 반영하고 필요 시 피해 보정을 처리한다.
- 공통 피해 처리와 캐릭터별 계산 공식의 분리가 필요하면 CalculateDamage를 virtual로 두는 방식이 가능하다. 지금 모든 캐릭터에 별도 상속 클래스를 강제하지 않는다.
- 동일 프레임의 동기 Effect 호출은 메인 스레드에서 순차 처리되므로 그 자체만으로 큐가 필요하지 않다. 연쇄 효과 순서 제어가 실제 필요해질 때 큐를 고려한다.
- 피해가 적용되는 기본 동작은 최근 개발 대화에서 테스트 성공을 보고했다.

### 7.1 수치 제공 방식 (최신 결정)

ValueProvider, Context.Value, IValueProvider를 전달하는 오버로드 등 여러 방식을 검토했지만 현재는 범용 수치 제공자 추상화를 보류한다.

- Damage는 기본 고정 피해, Burn은 필요한 불 스택을 직접 조회하여 피해를 처리하는 방식으로 구현 가능하다.
- Frozen 등 개별 효과는 실제 필요할 때 별도 Effect로 추가한다. Frozen의 정확한 게임 규칙은 미확정이다.
- 수치 계산 코드가 실제로 반복되는 시점에 ConstantValue, StatValue, ElementStackValue 등 ValueProvider를 추출할 수 있다.
- 현재 단순하고 작동하는 코드를 우선하며 Damage 전용 분기문을 Element 내부에 만드는 것은 피한다.

## 8. 원소 시스템 (Element)

### 8.1 설계 의도

원소 스택은 일반 버프/디버프와 분리된 전투 자원이다. Fire, Water, Wind, Poison 등이 논의되었으나 최종 원소 목록과 각각의 효과는 확정되지 않았다.

- ElementComponent: 원소 생성, 보관, 조회, 삭제, 전체 원소 실행.
- Element: 런타임 스택과 Effect 실행 및 감소 처리.
- ElementData(SO): 원소 타입, 아이콘, Effect 목록, 감소량 등의 설정.
- ElementType: enum 기반 원소 식별자. SO 객체 자체로도 구분 가능하지만 종류별 접근 편의성을 위해 타입을 선택했다.
- AddElementStack : Effect: 대상의 ElementComponent에 ElementData와 부여량 전달.

```text
ElementComponent
 └─ Dictionary<ElementType, Element>
      └─ Element (Stack, Data 참조)
           └─ ElementData (SO, Type, Effects, 감소 설정)
```

FireElement/WaterElement 등 별도 상속 계층은 현재 만들지 않는다. 공통 동작이 데이터와 Effect 조합으로 표현 가능하기 때문이다. 타입 하나당 대표 SO 하나를 사용하는 것을 기본 규칙으로 한다.

### 8.2 생명주기

1. 외부 Effect가 ElementData 및 부여량을 전달한다.
2. Component에서 data.Type을 조회한다.
3. 존재하면 기존 Element.AddStack, 없으면 new Element(data) 후 등록 및 AddStack.
4. PreTurn에 Component.Execute를 호출한다.
5. Element별 Effect를 순차 실행하고 스택 감소 규칙을 적용한다.
6. 스택이 0인 Element는 Component에서 정리한다.

실행 예시(설계 설명이며 현재 코드에 대한 패치가 아님):

```csharp
public void AddStack(ElementData data, int amount)
{
    if (data == null || amount <= 0) return;
    if (!elements.TryGetValue(data.Type, out var element))
    {
        element = new Element(data);
        elements.Add(data.Type, element);
    }
    element.AddStack(amount);
}
```

Element 실행에서 EffectContext와 CancellationToken을 받을 수 있다. Effect 자체는 동기 호출하고 시각 연출이 필요한 경우에만 비동기로 기다린다. Dictionary 순회 중 추가/삭제가 발생하면 문제가 생길 수 있으므로 현재는 실행 종료 후 정리하고, 향후 연쇄 원소 변경이 필요할 때 처리 정책을 정한다. Dictionary 순회 순서를 게임 규칙으로 의존하지 않는다.

최소 완료 기준: 불 스택 부여 → PreTurn 피해 발생 → 스택 감소 → 0에서 제거. 스택당 피해 공식, 원소별 발동 순서와 감소 수치는 아직 최종 확정되지 않았다.

## 9. Buff / Debuff 및 면역

- BuffComponent와 ElementComponent를 분리하는 방향이다.
- BuffComponent는 강화/약화/면역 등 캐릭터 규칙을 변경하는 상태를 관리한다. Buff와 Debuff 분류를 통해 전체 부정적 상태 제거 등의 효과를 구현할 수 있어야 한다.
- 일시적/영구적 상태를 고려한다. Stack(중첩 수치)과 Duration(남은 지속시간)은 의미가 다르며 동시에 존재할 수 있다. 실제 필요한 상태부터 구현한다.
- 모든 캐릭터는 기본적으로 원소를 받을 수 있도록 하고, 면역은 별도의 버프 규칙으로 판단한다. 원소 인스턴스가 없다는 이유만으로 면역으로 취급하던 초기 설계는 폐기했다.
- 원소 스택 부여 가능 여부(CanAddStack)와 원소 효과 발동 가능 여부(CanExecute)는 독립적이다. 예: 불 스택은 쌓이지만 화상 피해는 받지 않는 적.
- Status/Element 쪽에서 면역 조건을 확인한 뒤 Effect를 실행할지 결정한다. DamageReceiver가 모든 원소의 규칙을 알 필요는 없다.
- BuffComponent 변경 알림으로 조건을 갱신하는 방식과 실행 시 직접 조회하는 방식 모두 논의했으며 구체적인 구현은 미확정/보류이다. 여러 면역 버프가 있을 때 하나의 해제로 면역 전체가 해제되지 않도록 주의.
- PreTurn에는 원소 효과 발동, PostTurn에는 버프 지속시간 및 만료 처리. 조건 갱신은 효과 발동과 별개이다.
- 직접 속성 공격/속성 피해는 추후 검토. 영구 버프의 해제 가능 여부, 새 버프의 첫 턴 지속시간 감소 규칙 등도 미확정이다.

## 10. 방과 던전

### 10.1 Room

- Room 상태는 NotEntered / InProgress / Completed 세 가지로 관리한다.
- 입장 가능 여부는 진행 상태와 별개로 현재 경로에서 선택 가능한지 확인한다.
- 진행 중에는 방 종류에 맞는 기능을 실행한다. 완료 시 필요한 보상을 처리하고 비활성화한다.
- BattleRoom, BossRoom은 기존 설계에 있었고, WorkbenchRoom, RewardRoom, ShopRoom 등은 후보이다. 전체 방 종류나 상점이 필수인지 아직 확정되지 않았다.
- 던전은 방 연결과 현재 위치, 이동 가능 여부를 담당하고 Room은 개별 방의 진행을 담당한다.

### 10.2 절차적 맵 생성

개발자가 제안한 알고리즘:

1. 층/열 격자를 생성한다.
2. 시작 지점을 선택한다.
3. 매 층 다음 노드를 현재 x 기준 -1, 0, +1 중 하나로 랜덤 선택한다.
4. 끝 층까지 하나의 경로를 생성한다.
5. 기존 경로와 X자 교차가 생기면 해당 후보 경로를 폐기하고 다시 생성한다.
6. 필요한 경로 수만큼 반복한다. 합류/분기는 허용한다.
7. 완성 맵을 검사하고 규칙을 만족하지 않으면 재생성한다.
8. 노드의 방 종류를 규칙에 따라 배정한다.

구현 시 격자 경계, 최대 재시도 횟수, 후보 경로의 부분 등록 방지, 시작점에서 끝까지 연결 여부를 확인한다. 격자 크기, 층수, 시작점 수, 방 배치 확률과 제한은 미확정이다.

### 10.3 시드런

- 동일 시드로 던전 생성 결과를 재현할 수 있도록 한다.
- 맵, 방 종류, 적 구성, 보상 등 생성 요소를 시드 기반으로 만드는 것이 목표이다.
- 맵/보상/전투 난수를 분리하고 방별 고유 ID로 파생 시드를 생성하는 방안을 권장했으나 구체적 난수 알고리즘은 미확정이다.
- 동일 시드와 동일 게임 버전에서의 재현성을 목표로 하되 플레이어 선택에 따라 달라지는 전투 및 보상 결과의 범위는 별도 규칙을 정한다.
- 시드 입력 UI, 저장 및 이어하기, 버전 간 시드 호환성은 추후 확정한다.

## 11. 실제 개발 현황과 자료 구분

| 영역 | 대화상 확인된 상태 |
|---|---|
| 기존 DC | Bullet/Module, 실린더, 카트리지, 덱, 인벤토리 및 장착 관련 기능 작성 경험 있음. 현재 정상 동작/완성 범위는 재검증 필요 |
| 최근 Enemy | 이동, 근접 공격, Selector/Action, 애니메이션 연동을 구현하고 테스트했다고 보고함 |
| 최근 Stat | 조립형 Stat 구현 및 구성 확인 |
| 최근 Effect/Damage | 몬스터 공격으로 플레이어 피해 적용 성공 보고 |
| Element | 초기 클래스 코드 작성, SO+타입 기반 구조 및 스택 관리 설계 논의. 전체 작동 테스트 미확인 |
| Buff/Debuff | 책임 분리 및 Pre/Post 설계, 구현 미확인 |
| Room/Dungeon | 큰 구조와 알고리즘 기획, 구현 미확인 |
| 통합 | 기존 DC로 복귀 및 신규 Enemy 이식 방안 논의. 실제 이식 여부 미확인 |

### 11.1 이번 문서 작성 시 직접 확인한 과거 업로드 코드

이 파일들은 현재 로컬 저장소 전체가 아니다. 최근 리팩토링 구조와 혼용하지 않는다.

- ActionData.cs: ScriptableObject에 SerializeReference, SR 기반 List<Effect> 보관.
- AttackAction.cs: IEnemyAction 구현, EffectContext에 Target/Instigator/Effects를 넣고 target.ApplyEffect(context)를 호출.
- Effect.cs: Effects 네임스페이스, Serializable 추상 클래스, Execute(IEffectReceiver target, IEffectReceiver instigator).
- EffectContext.cs: IEffectReceiver Target/Instigator와 List<Effect> 포함.
- Damage.cs: 고정 int damage, target이 IDamageable이면 TakeDamage 호출.
- BulletObjectCreator.cs: Type→BulletObject 프리팹 매핑, Cartridge/Chamber/Shooting 객체를 생성하여 Setup(bullet) 호출. ModuleBullet 필드도 있으나 매핑에는 포함되지 않음.
- CartridgeCreator.cs: CartridgeSlot 프리팹 생성.
- EnemySpawner.cs / SpawnArea.cs: BoxCollider2D 기반 스폰 영역, 랜덤 x 좌표, 장애물 검사, 제한된 시도 횟수, 영역 확장. 이 코드에는 시드 전용 난수 구현이 확인되지 않음.

이 코드의 API와 최근 대화상 API가 다르다는 점이 통합 시 확인해야 할 핵심이다.

## 12. 우선순위 및 최소 완료 기준

1. 기존 DC와 최근 Enemy 시스템의 실제 코드를 비교하고 재사용 범위를 정한다. 기존 플레이어 기능을 불필요하게 재작성하지 않는다.
2. Enemy, Character, Stat, Effect의 연결 지점을 맞추고 피해 적용을 재검증한다.
3. 불 스택 부여, PreTurn 발동, 감소 및 삭제를 구현한다. Burn 같은 개별 Effect부터 사용한다.
4. 필요한 최소 Buff/Debuff 기능과 Module/Bullet 연동을 구현한다.
5. 기존 Deck/Cartridge/Cylinder/Workbench를 재사용하고 전투 시작부터 승패까지 완성한다.
6. 방 상태, 보상, 시드 맵 생성, 방 이동을 연결한다.
7. 최소한의 적/총알/모듈/보스 콘텐츠를 넣어 던전 한 판을 완주할 수 있게 한다.
8. 통합 테스트, 진행 차단 버그 수정, 포트폴리오용 빌드/영상/기술 설명을 준비한다.

1개월 일정은 공격적인 목표이다. 이식 비용과 실제 테스트 시간은 아직 측정되지 않았다. 시간이 부족하면 기능 범위와 연출을 줄이되 플레이 사이클은 완성한다.

## 13. 보류 및 미확정 기획

- ValueProvider 범용화, 결과 전달용 EffectSequence, 복잡한 연쇄 효과 순서/무한 발동 방지.
- 직접 속성 공격과 속성 상성, 원소별 최종 효과 및 수치, 스택 소비 조합의 구체적 콘텐츠.
- 모든 Buff/Element 면역 규칙의 범용화, 상태 간 공통 부모 클래스.
- 데이터 기반 컴포넌트 자동 생성, 커스텀 Inspector, Excel/CSV 자동화.
- 상점/경제/보상 확률/성장 수치, 던전 층수와 난이도, 보스 패턴.
- 저장/불러오기, 메타 성장, 스토리/세계관, 아트 스타일, 사운드, 출시 범위 및 최종 밸런스.

미확정 사항은 임의로 확정된 기획처럼 취급하지 않는다. 최소 기능에 필요한 임시 결정은 명시하고 진행한다.

## 14. 개발 원칙

- 게임 완성 및 취업용 결과물을 우선한다. 범용 프레임워크 제작이 목표가 아니다.
- 작동하는 기존 코드와 프리팹을 우선 재사용한다.
- 단순한 중복이나 미관상의 이유로 전체 리팩토링을 하지 않는다.
- 구체적으로 구현하고 실제 반복과 문제를 발견한 뒤 추상화한다.
- 새로운 기능을 추가할 수 없거나 실제 버그가 발생하는 부분만 우선 수정한다.
- 개발자는 코드를 직접 이해하고 작성하는 경험을 중요하게 생각한다. Codex는 설계 토론, 코드 분석, 설명 및 요청된 범위의 변경을 지원한다.
- 구현 완료, 설계 결정, 테스트 완료를 구분하여 기록한다. 커밋이 없다는 이유로 개발 활동이 없었다고 단정하지 않는다.
- 매일 작업 종료 시 변경 사항, 설계 결정 및 이유, 테스트 결과, 남은 작업을 개발 일지에 정리한다.
