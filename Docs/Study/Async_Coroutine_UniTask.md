# C# 비동기 프로그래밍 정리 — Coroutine과 UniTask

## 1. 동기와 비동기

### 동기(Synchronous)

호출한 작업이 완료될 때까지 다음 작업을 진행하지 못하는 방식.

```csharp
LoadData();
InitializeSettings();
InitializeSound();
```

`LoadData()`가 메인 스레드에서 3초 동안 실행된다면 그동안 Unity는 다음 프레임으로 넘어가지 못한다.

### 비동기(Asynchronous)

작업이 완료되기 전에 호출자에게 제어권을 반환할 수 있는 방식.

```csharp
await LoadDataAsync();

InitializeSettings();
InitializeSound();
```

`LoadDataAsync()`의 완료를 기다리는 동안 메인 스레드는 다른 작업을 처리할 수 있다.

### 순차 실행과 동시 실행

동기와 비동기, 순차 실행과 동시 실행은 별개의 개념이다.

| 구분 | 실행 방식 |
|---|---|
| 동기 순차 실행 | A 완료 → B 완료 → C 완료 |
| 비동기 순차 실행 | A 완료 → B 완료 → C 완료, 대기 중 다른 작업 가능 |
| 비동기 동시 실행 | A, B, C의 진행 시간이 겹칠 수 있음 |

```csharp
// 비동기 순차 실행
await LoadAAsync();
await LoadBAsync();
await LoadCAsync();
```

```csharp
// 비동기 동시 실행
await UniTask.WhenAll(
    LoadAAsync(),
    LoadBAsync(),
    LoadCAsync()
);
```

**비동기와 멀티스레드는 서로 다른 개념이다.** 비동기 작업은 하나의 스레드에서도 구현할 수 있다.

---

## 2. 메인 스레드에서 비동기가 가능한 이유

Unity는 PlayerLoop라는 반복 실행 구조를 가지고 있다.

```text
Frame 1
 ├─ Input
 ├─ Update
 ├─ LateUpdate
 └─ Render

Frame 2
 ├─ Input
 ├─ Update
 ├─ LateUpdate
 └─ Render
```

비동기 함수는 대기가 필요한 시점에 현재 실행 상태를 저장하고 제어권을 반환한다.

```csharp
async UniTask Example()
{
    Debug.Log("A");

    await UniTask.NextFrame();

    Debug.Log("B");

    await UniTask.NextFrame();

    Debug.Log("C");
}
```

```text
Frame 1 : A 출력 → 상태 저장 → 제어권 반환
Frame 2 : B 출력 → 상태 저장 → 제어권 반환
Frame 3 : C 출력 → 작업 종료
```

메인 스레드는 비동기 함수가 중단된 동안 다른 게임 로직을 수행하고 다음 프레임으로 넘어갈 수 있다.

### 주의사항

```csharp
async UniTask GenerateMapAsync()
{
    await UniTask.NextFrame();

    GenerateMap();
}
```

`GenerateMap()`이 3초 걸리는 동기 연산이라면 다음 프레임에서 3초 동안 게임이 멈춘다.

`async`와 `await`가 무거운 연산을 자동으로 분산하거나 다른 스레드로 옮겨주지는 않는다.

| 해결 방법 | 적용 대상 |
|---|---|
| 비동기 대기 | 애니메이션, 시간, 작업 완료 대기 |
| 프레임 분산 | 대량의 오브젝트 생성, 방 선행 생성 |
| 멀티스레드 | Unity API에 의존하지 않는 무거운 연산 |
| 비동기 I/O | 파일 읽기, 네트워크 통신 |

---

## 3. 상태 머신(State Machine)

Coroutine과 UniTask 모두 실행을 중단하고 재개하기 위해 상태 머신을 활용한다.

상태 머신은 다음 정보를 관리한다.

- 현재 실행 위치
- 중단 이후에도 필요한 지역 변수
- 현재 대기 중인 작업에 필요한 정보

다음과 같은 코드가 있다고 가정한다.

```csharp
async UniTask Example()
{
    int damage = 100;

    await UniTask.NextFrame();

    damage += 50;

    Debug.Log(damage);
}
```

컴파일러가 생성하는 상태 머신을 개념적으로 단순화하면 다음과 같다.

```csharp
struct ExampleStateMachine
{
    private int state;
    private int damage;

    public void MoveNext()
    {
        switch (state)
        {
            case 0:
            {
                damage = 100;
                state = 1;

                // 다음 프레임에 실행하도록 등록
                return;
            }

            case 1:
            {
                damage += 50;
                Debug.Log(damage);
                state = 2;
                return;
            }
        }
    }
}
```

실제 컴파일 결과를 설명하기 위한 의사 코드이며, Awaiter와 Builder 등의 세부 구현은 생략했다.

기존 지역 변수가 상태 머신의 필드로 보관되므로 중단 이후에도 값을 유지할 수 있다.

---

## 4. Coroutine의 동작 원리

### IEnumerator

| 인터페이스 | 역할 |
|---|---|
| `IEnumerable` | 열거 가능한 객체 |
| `IEnumerator` | 실제 열거를 수행하며 현재 상태를 관리하는 객체 |

`IEnumerator`의 핵심 기능은 다음과 같다.

- `MoveNext()` — 다음 중단 지점까지 실행
- `Current` — 현재 반환된 값 조회

```csharp
IEnumerator Example()
{
    Debug.Log("A");

    yield return null;

    Debug.Log("B");

    yield return null;

    Debug.Log("C");
}
```

직접 실행한다면 다음과 같이 동작한다.

```csharp
IEnumerator routine = Example();

routine.MoveNext(); // A 출력, true
routine.MoveNext(); // B 출력, true
routine.MoveNext(); // C 출력, false
```

### Unity Coroutine

Unity는 `IEnumerator`를 받아 `Current`에 반환된 값을 확인하고 다음 `MoveNext()` 호출 시점을 결정한다.

```text
StartCoroutine()
    ↓
MoveNext()
    ↓
yield return
    ↓
Current 확인
    ↓
대기 조건 충족
    ↓
MoveNext()
    ↓
반복 또는 종료
```

| 반환값 | 실행 재개 조건 |
|---|---|
| `null` | 다음 프레임 |
| `WaitForSeconds` | 지정한 게임 시간 경과 |
| `WaitUntil` | 조건 충족 |
| `WaitWhile` | 조건이 false가 됨 |
| `WaitForFixedUpdate` | 다음 물리 업데이트 시점 |
| `WaitForEndOfFrame` | 프레임 렌더링 종료 시점 |

---

## 5. Coroutine의 메모리 할당

코루틴을 새롭게 실행하면 컴파일러가 생성한 이터레이터 상태 머신 객체가 일반적으로 힙에 할당된다.

다만 모든 `yield return`에서 객체가 생성되는 것은 아니다.

| 코드 | 관리 힙 추가 할당 |
|---|---|
| 새로운 코루틴 생성 및 시작 | O |
| `yield return null` | X |
| `yield return new WaitForSeconds(1f)` | O |
| `yield return`으로 캐싱된 대기 객체 반환 | X |
| `yield return new WaitUntil(...)` | O |
| `yield return 0` | O — Boxing |

### 반복적인 객체 생성

```csharp
IEnumerator Example()
{
    while (true)
    {
        yield return new WaitForSeconds(1f);
    }
}
```

반복할 때마다 새로운 `WaitForSeconds` 객체가 생성된다.

### 대기 객체 캐싱

```csharp
private readonly WaitForSeconds wait = new WaitForSeconds(1f);

IEnumerator Example()
{
    while (true)
    {
        yield return wait;
    }
}
```

고정된 대기 시간이라면 객체를 재사용하여 반복적인 할당을 줄일 수 있다.

---

## 6. UniTask의 동작 원리

UniTask는 C#의 `async/await`와 상태 머신을 기반으로 동작한다.

프로젝트에 설치된 UniTask의 주요 구성 요소는 다음과 같다.

| 구성 요소 | 역할 |
|---|---|
| `UniTask` | 비동기 작업의 완료 상태와 결과 접근 |
| `IAsyncStateMachine` | 컴파일러가 생성한 상태 머신의 인터페이스 |
| `Awaiter` | 작업 완료 여부 확인 및 재개 함수 등록 |
| `AsyncUniTaskMethodBuilder` | 비동기 메서드 실행 및 상태 머신 관리 |
| `StateMachineRunner` | 상태 머신 보관 및 실행 재개 |
| `PlayerLoopRunner` | Unity PlayerLoop에 등록된 작업 실행 |
| `TaskPool` | 내부 객체 재사용 |

### 실행 흐름

```text
비동기 함수 호출
    ↓
상태 머신 생성
    ↓
MoveNext()
    ↓
await 대상의 완료 여부 확인
    │
    ├─ 완료 → 즉시 다음 코드 실행
    │
    └─ 미완료
         ├─ 실행 상태 보관
         ├─ 재개 함수 등록
         └─ 제어권 반환
                ↓
            작업 완료
                ↓
            MoveNext()
                ↓
            이어서 실행
```

`await`를 사용하더라도 대상 작업이 이미 완료되어 있다면 실행이 중단되지 않을 수 있다.

---

## 7. 구조체 상태 머신은 어떻게 유지되는가?

### 구조체와 메모리

구조체는 값 타입이며 저장 위치는 사용되는 방식에 따라 달라진다.

```csharp
public struct PlayerStat
{
    public int HP;
    public int Attack;
}

public class Player
{
    public PlayerStat Stat;
}
```

```text
Stack                      Heap
┌─────────────┐            ┌──────────────────┐
│ Player 참조 │ ─────────▶ │ Player 객체       │
└─────────────┘            │ ┌──────────────┐ │
                           │ │ PlayerStat   │ │
                           │ │ HP           │ │
                           │ │ Attack       │ │
                           │ └──────────────┘ │
                           └──────────────────┘
```

클래스의 필드인 구조체는 클래스 객체 내부에 포함되어 힙에 존재할 수 있다. 이 과정에서 Boxing은 필요하지 않다.

### UniTask의 실제 구현

DC에 설치된 [StateMachineRunner.cs](https://github.com/Cysharp/UniTask/blob/e5acc106ee196bc5a32fb14cdf2987b0f96d11e0/src/UniTask/Assets/Plugins/UniTask/Runtime/CompilerServices/StateMachineRunner.cs#L128)를 확인한 결과, 내부적으로 다음과 같은 구조를 사용한다.

```csharp
internal sealed class AsyncUniTask<TStateMachine>
    where TStateMachine : IAsyncStateMachine
{
    static TaskPool<AsyncUniTask<TStateMachine>> pool;

    TStateMachine stateMachine;

    void Run()
    {
        stateMachine.MoveNext();
    }
}
```

Release 빌드에서 구조체 상태 머신을 사용하는 경우 최초로 실제 실행 중단이 필요한 시점에 Runner 객체를 풀에서 가져온다.

```csharp
if (!pool.TryPop(out var result))
{
    result = new AsyncUniTask<TStateMachine>();
}

result.stateMachine = stateMachine;
```

```text
Heap
┌────────────────────────────────┐
│ AsyncUniTask<TStateMachine>    │ ← 클래스
│                                │
│  ┌──────────────────────────┐  │
│  │ StateMachine             │  │ ← 구조체
│  │ 실행 위치                 │  │
│  │ 지역 변수                 │  │
│  │ Awaiter                  │  │
│  └──────────────────────────┘  │
└────────────────────────────────┘
```

기존 호출 스택이 해제되더라도 Runner 객체에 상태 머신이 보관되어 실행을 재개할 수 있다.

작업 결과가 소비되고 반환 처리되면 상태를 초기화하여 풀에 반환한다.

```csharp
stateMachine = default;
pool.TryPush(this);
```

### 관련 개념 구분

| 개념 | 의미 |
|---|---|
| Scope | 코드에서 변수에 접근할 수 있는 범위 |
| Lifetime | 변수의 저장 공간이 유효한 기간 |
| Stack Frame | 메서드 호출을 위한 스택상의 공간 |

---

## 8. Coroutine과 UniTask 비교

| 항목 | Coroutine | UniTask |
|---|---|---|
| 핵심 원리 | 상태 머신 | 상태 머신 |
| 기반 | IEnumerator | async/await |
| 상태 머신 | 일반적으로 클래스 | 일반적으로 구조체(Release) |
| 실행 재개 | MoveNext() | MoveNext() |
| 실행 중단 | yield return | 미완료 작업에 대한 await |
| 실행 관리 | Unity 코루틴 스케줄러 | Awaiter 및 PlayerLoop 등 |
| 객체 풀링 | 기본 제공하지 않음 | 내부적으로 활용 |
| 결과값 반환 | 별도 처리 필요 | UniTask\<T> |
| 취소 처리 | StopCoroutine 등 | CancellationToken |
| 복수 작업 대기 | 별도 구현 필요 | WhenAll, WhenAny |
| 예외 전달 | 제한적 | await를 통한 전달 |
| GC 발생 가능성 | 있음 | 있음 |

### 성능상 주의사항

- 구조체를 사용해도 상황에 따라 힙 할당이 발생한다.
- UniTask도 풀 부족, 람다 캡처 등으로 메모리가 할당될 수 있다.
- 메모리 할당량과 CPU 실행 속도는 별개의 성능 지표다.
- UniTask가 모든 상황에서 Coroutine보다 빠르다고 단정할 수 없다.
- 실제 성능 차이는 동일한 조건에서 프로파일링하여 판단해야 한다.

---

## 9. DeadCylinder 프로젝트 적용 사례

### 방 선행 생성 — 프레임 분산

[RoomManager.cs](../../Assets/_Scripts/Room/RoomManager.cs#L60)

```csharp
await UniTask.NextFrame(token);
```

다음 층의 방들을 여러 프레임에 걸쳐 생성하여 특정 프레임에 작업이 집중되는 현상을 완화한다.

### 적 이동 — 조건부 대기

[EnemyMovement.cs](../../Assets/_Scripts/Character/Enemy/EnemyMovement.cs#L35)

```csharp
await UniTask.WaitUntil(
    () => !tween.IsActive(),
    cancellationToken: token);
```

DOTween의 이동 완료를 기다린 후 다음 행동을 진행한다.

### 여러 적의 행동 — 동시 진행

```csharp
await UniTask.WhenAll(enemyTasks);
```

여러 적의 행동을 함께 진행하고 모든 행동이 종료되면 다음 단계로 넘어간다.

### 적 행동 결과 반환

```csharp
bool consumed = await action.Execute(
    enemy,
    target,
    token);
```

행동의 완료와 함께 행동 횟수 소모 여부를 반환받는다.

### GameManager 초기화 — 순차 진행

현재 PlayerPrefs 조회와 설정값 검증은 동기적으로 처리한다.

추후 파일 비동기 로딩, Addressables, 씬 전환 등의 작업이 추가되면 실제 완료 대기가 필요한 부분에 `await`를 적용한다.

---

## 10. 핵심 요약

> Coroutine과 UniTask는 상태 머신을 이용하여 실행 상태를 보관하고, 제어권을 반환한 뒤 필요한 시점에 실행을 재개한다.

- 비동기는 하나의 스레드에서도 구현할 수 있다.
- `await`는 미완료 작업을 기다리는 동안 현재 함수의 실행을 중단할 수 있다.
- Coroutine은 IEnumerator의 반복 실행 구조를 활용한다.
- UniTask는 async/await 상태 머신과 Awaiter를 활용한다.
- 구조체는 힙에도 존재할 수 있다.
- UniTask는 구조체와 객체 풀링을 활용하여 반복적인 메모리 할당을 줄인다.
- 무거운 연산은 별도의 프레임 분산이나 멀티스레드 처리가 필요하다.

## 참고 자료

- [Unity 공식 문서 — Coroutine](https://docs.unity3d.com/6000.3/Documentation/Manual/Coroutines.html)
- [Microsoft 공식 문서 — yield](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Microsoft 공식 문서 — 변수의 수명](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/variables)
- [UniTask 실제 소스 — StateMachineRunner.cs](https://github.com/Cysharp/UniTask/blob/e5acc106ee196bc5a32fb14cdf2987b0f96d11e0/src/UniTask/Assets/Plugins/UniTask/Runtime/CompilerServices/StateMachineRunner.cs)
- [UniTask 실제 소스 — AsyncUniTaskMethodBuilder.cs](https://github.com/Cysharp/UniTask/blob/e5acc106ee196bc5a32fb14cdf2987b0f96d11e0/src/UniTask/Assets/Plugins/UniTask/Runtime/CompilerServices/AsyncUniTaskMethodBuilder.cs)
