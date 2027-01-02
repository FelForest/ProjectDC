# DeadCylinder — Stack 기반 Popup UI 관리 시스템

커밋 `2b42e49`에서 구현한 팝업 생명주기와 이후 추가한 주소 중복 검사를 다룬다. 이 문서는 게임에서 일시정지 창을 연 뒤 설정창으로 들어갔다가 돌아오는 과정을 따라 팝업의 생성, 입력 제어, 제거 및 리소스 해제를 설명한다.

## 1. 팝업을 스택으로 관리하는 이유

**마지막에 열린 팝업이 먼저 닫힌다.** 설정창을 닫으면 기존 일시정지 창으로 돌아가고, 일시정지 창까지 닫으면 게임이 재개된다. 이 순서는 스택의 후입선출(LIFO) 규칙과 일치한다.

각 팝업이 이전 화면을 직접 기억할 필요는 없다. `UIManager`가 열린 팝업을 순서대로 보관하므로 설정창은 타이틀에서 열렸는지, 일시정지 창에서 열렸는지 몰라도 같은 방식으로 닫을 수 있다.

```text
게임 진행       ESC           설정 선택        뒤로가기       계속하기
                             ┌─────────┐
                             │ Setting │ ← Top
              ┌─────────┐    ├─────────┤    ┌─────────┐
   Empty  →   │  Pause  │ →  │  Pause  │ →  │  Pause  │ →  Empty
              └─────────┘    └─────────┘    └─────────┘
```

| 동작 | 스택 상태 (아래 → 위) | 입력을 받는 팝업 | 게임 시간 |
|---|---|---|---|
| 게임 시작 | 비어 있음 | 없음 | 기존 배율 |
| ESC | Pause | Pause | 0 |
| 설정 버튼 | Pause → Setting | Setting | 0 |
| 오디오 탭 선택 | Pause → Setting | Setting | 0 |
| 뒤로가기 | Pause | Pause | 0 |
| 계속하기 | 비어 있음 | 없음 | 기존 배율 복구 |

탭 전환은 `SettingPopup` 내부의 표시 변경이다. 따라서 오디오 탭에서 뒤로가기를 누르면 설정창 전체가 닫힌다.

## 2. 클래스별 책임

| 클래스 | 역할 |
|---|---|
| [UIManager](../Assets/_Scripts/Manager/UIManager.cs) | 팝업 생성, 스택 순서, 입력 상태, Addressables 핸들 관리 |
| [GameManager](../Assets/_Scripts/Manager/GameManager.cs) | 로딩 중 입력 차단, 일시정지와 기존 시간 배율 복구 |
| [InputManager](../Assets/_Scripts/Manager/InputManager.cs) | InputAction 입력 감지 및 OnBackPressed 발행 |
| [PausePopup](../Assets/_Scripts/UI/PopupUI/PausePopup.cs) | 열림·닫힘에 따라 GameManager에 정지·재개 요청 |
| [PopupUI](../Assets/_Scripts/UI/PopupUI/PopupUI.cs) | 이벤트 구독과 해제, 입력 제어, 공통 생명주기 제공 |
| [SettingPopup](../Assets/_Scripts/UI/PopupUI/SettingPopup.cs) | 탭 전환, 설정 적용, 자신의 닫기 요청 |

주요 프리팹은 [GameManager](../Assets/Prefabs/GameManager.prefab), [PausePopup](../Assets/Prefabs/UI/Popup/PausePopup.prefab), [SettingPopup](../Assets/Prefabs/UI/Popup/SettingPopup.prefab)이다. 팝업 주소는 [Constants.UI.Popup](../Assets/_Scripts/General/Constants.cs)과 [Addressables UI 그룹](../Assets/AddressableAssetsData/AssetGroups/UI.asset)에서 확인할 수 있다.

## 3. 스택 한 칸에 저장되는 정보

```csharp
private readonly Stack<(string address, PopupUI popup, AsyncOperationHandle<GameObject> handle)>
    popupStack = new();

private readonly HashSet<string> openedPopupAddresses = new();
```

| 필드 | 예시 | 용도 |
|---|---|---|
| `address` | `UI/Popup/Setting` | 같은 주소의 팝업이 이미 열려 있는지 확인한다. |
| `popup` | 생성된 `SettingPopup` 컴포넌트 | 입력 상태를 바꾸거나 생명주기 메서드를 호출한다. |
| `handle` | `InstantiateAsync`가 반환한 작업 핸들 | 생성한 인스턴스에 대응하는 Addressables 작업을 해제한다. |

`Push()`는 새 항목을 올리고, `Peek()`는 제거하지 않고 맨 위 항목을 확인하며, `Pop()`은 맨 위 항목을 꺼낸다. `Count`는 열린 팝업 수다. `Push()`는 분할 상환 O(1), 나머지 세 연산은 O(1)이다. 팝업의 순서는 `popupStack`이 관리하고, 열린 주소의 존재 여부는 `openedPopupAddresses`가 관리한다.

동시에 열린 팝업 수를 n이라 할 때, 기존 스택 순회의 최악 시간 복잡도는 O(n)이었다. `HashSet<string>.Contains()`는 평균 O(1)에 조회하며 주소 집합에 O(n)의 추가 공간을 사용한다. 이는 조회 연산의 복잡도 비교이며 실제 로딩 시간은 측정하지 않았다.

## 4. 뒤로가기 입력이 전달되는 과정

```text
InputManager.backAction.performed
    → OnBackPressed
    → GameManager.HandleBack()
    → UIManager.HandleBack()
```

`InputManager`는 `<Keyboard>/escape` 입력을 이벤트로 전달한다. GM은 `OnEnable()`에서 구독하고 `OnDisable()`에서 해제한다. 입력을 받으면 씬 로드 및 초기화 상태부터 확인한다.

```csharp
private void HandleBack()
{
    if (isLoadingScene || sceneSetupCts != null)
    {
        return;
    }

    uiManager.HandleBack();
}
```

실제 화면을 닫을지 열지는 `UIManager`가 결정한다.

```csharp
public void HandleBack()
{
    if (openingPopup != null)
    {
        return;
    }

    if (popupStack.Count > 0)
    {
        ClosePopup();
        return;
    }

    if (SceneManager.GetActiveScene().name == Constants.Scene.Game)
    {
        OpenPopupAsync(
            Constants.UI.Popup.Pause,
            destroyCancellationToken).Forget();
    }
}
```

팝업이 있으면 씬에 관계없이 최상단 하나를 닫는다. 스택이 비었을 때는 GameScene에서만 일시정지 창을 연다. 타이틀에서 설정창을 닫아도 일시정지 창이 새로 열리지 않는 이유다.

## 5. OpenPopupAsync — 요청부터 스택 등록까지

### 5.1. 중복 요청 검사

```csharp
token.ThrowIfCancellationRequested();

if (openingPopup != null ||
    string.IsNullOrWhiteSpace(address) ||
    openedPopupAddresses.Contains(address))
{
    return false;
}
```

두 검사는 서로 다른 시점을 다룬다.

- `openingPopup`은 아직 스택에 등록되지 않은 생성 작업까지 보호한다. 로딩 중에는 다른 주소의 요청도 거부하며 대기열에 넣지 않는다.
- 주소 비교는 생성이 끝난 팝업이 하단에 가려져 있어도 같은 주소로 다시 열리지 않도록 한다.

### 5.2. 비동기 생성과 초기화

호출자가 전달한 토큰과 `UIManager`의 `destroyCancellationToken`을 연결해 `openingPopup`에 저장한다. 생성 요청 당시 활성 씬도 `popupScene`에 기록한다. `ClearPopup()`은 이 생성 작업에 취소를 요청할 수 있다.

Main UI와 팝업은 다음 생성 메서드를 공유한다.

```csharp
private static async UniTask<(T ui, AsyncOperationHandle<GameObject> handle)> LoadUIAsync<T>(
    string address, Transform parent, CancellationToken token) where T : UIBase
{
    token.ThrowIfCancellationRequested();

    AsyncOperationHandle<GameObject> handle =
        Addressables.InstantiateAsync(address, parent, trackHandle: false);

    try
    {
        GameObject instance = await handle.ToUniTask(
            cancellationToken: token,
            autoReleaseWhenCanceled: false);

        token.ThrowIfCancellationRequested();

        if (!instance.TryGetComponent<T>(out var ui))
        {
            throw new InvalidOperationException(
                $"{typeof(T).Name} 컴포넌트가 없습니다. Address: {address}");
        }

        await ui.SetupAsync(token);

        token.ThrowIfCancellationRequested();

        return (ui, handle);
    }
    catch
    {
        if (handle.IsValid())
        {
            Addressables.Release(handle);
        }

        throw;
    }
}
```

생성된 객체에 요청한 컴포넌트가 있는지 확인하고 `SetupAsync()`까지 끝나야 호출자에게 반환한다. `PopupUI.SetupAsync()`는 `bound`를 확인해 `Bind()`가 중복 실행되는 것을 막는다. 이 시점에는 아직 스택에 올라가지 않았다.

### 5.3. 표시 순서와 입력 제어

```csharp
if (popup.TryGetComponent<Canvas>(out var canvas) && canvas.isRootCanvas)
{
    if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
    {
        canvas.worldCamera = popupCamera;
    }

    canvas.sortingOrder = popupStack.Count;
}

popup.transform.SetAsLastSibling();
popup.SetInteractable(true);

if (popupStack.Count > 0)
{
    popupStack.Peek().popup.SetInteractable(false);
}
```

루트 Canvas라면 등록 직전의 스택 크기를 `sortingOrder`로 사용한다. 첫 팝업은 0, 다음 팝업은 1이다. `ScreenSpaceCamera` 모드에는 팝업 카메라를 연결하고, 형제 순서도 마지막으로 옮긴다.

이전 팝업은 활성 상태로 남겨 두고 `CanvasGroup`의 입력 설정만 변경한다.

```csharp
internal void SetInteractable(bool interactable)
{
    CanvasGroup group = GetComponent<CanvasGroup>();
    group.interactable = interactable;
    group.blocksRaycasts = interactable;
}
```

따라서 하단 팝업의 상태와 이벤트 구독이 유지된다. 다만 `blocksRaycasts = false`인 하단 팝업은 포인터를 막지 않는다. 게임 화면으로 클릭이 전달되지 않게 하려면 최상단 팝업의 배경도 필요한 영역에서 레이캐스트를 받아야 한다.

### 5.4. 생성 성공 후 주소 등록과 핸들 관리

`Contains()`는 주소를 조회만 한다. 비동기 로딩 중에는 `openingPopup`이 추가 요청을 막으므로 주소를 미리 예약할 필요가 없다. 생성과 초기화가 성공하면 `Push()` 직후에 `Add()`를 호출한다. 그 전에 실패하거나 취소되면 주소가 남지 않는다.

```csharp
popupStack.Push((address, popup, handle));
openedPopupAddresses.Add(address);
handle = default;

try
{
    popup.OnOpened();
}
catch
{
    // 열기 실패 시 스택과 이전 팝업의 입력 상태를 복구한다.
    if (popupStack.Count > 0 && popupStack.Peek().popup == popup)
    {
        CloseTopPopup();
    }

    throw;
}
```

`handle = default`는 지역 변수만 초기화한다. 스택에 복사된 핸들은 유효하며, 복사 자체가 별도의 로드 요청이나 참조 증가를 만들지는 않는다. 이 처리가 필요한 이유는 `OpenPopupAsync()`가 다음 정리 코드를 항상 실행하기 때문이다.

```csharp
finally
{
    openingPopup = null;
    if (handle.IsValid())
    {
        Addressables.Release(handle);
    }
}
```

| 작업이 끝난 지점 | 유효한 핸들을 해제하는 위치 |
|---|---|
| 생성 또는 초기화 실패 | `LoadUIAsync()`의 `catch` |
| 생성 결과를 받은 후 Push 전에 실패 | `OpenPopupAsync()`의 `finally` |
| Push 이후 정상 종료 또는 열림 처리 실패 | `ReleaseTopPopup()` |

`OnOpened()`에서 예외가 발생하면 해당 팝업이 여전히 최상단인지 확인하고 `CloseTopPopup()`으로 제거한다. 이 과정에서 이전 팝업의 입력도 복구된다. 일반 예외는 기록 후 `false`를 반환하고, 취소 예외는 호출자에게 전달한다.

## 6. 팝업 생명주기와 일시정지

| 메서드 | 호출 시점 | 역할 |
|---|---|---|
| `SetupAsync()` / `Bind()` | 생성 후 최초 초기화 | 버튼과 ViewModel 이벤트 구독 |
| `OnOpened()` | Push 직후 | 팝업이 열릴 때 필요한 동작 실행 |
| `SetInteractable(false)` | 다른 팝업에 가려질 때 | 기존 상태를 유지하면서 입력 차단 |
| `SetInteractable(true)` | 다시 최상단이 될 때 | 입력 복구 |
| `OnClosed()` | Pop 직후, 객체 비활성화 전 | 팝업을 닫을 때 필요한 동작 실행 |
| `OnDestroy()` / `Unbind()` | 초기화된 객체가 파괴될 때 | 이벤트 구독 해제 |

`PopupUI`는 빈 가상 메서드인 `OnOpened()`와 `OnClosed()`를 제공한다. `UIManager`는 팝업 타입을 검사하지 않고 이 메서드를 호출한다. 일시정지 창은 두 메서드를 다음과 같이 재정의한다.

```csharp
public override void OnOpened()
{
    GameManager.Instance.Pause();
}

public override void OnClosed()
{
    if (GameManager.Instance != null)
    {
        GameManager.Instance.Resume();
    }
}
```

**다른 팝업에 가려지는 것과 스택에서 제거되는 것은 다르다.** 설정창이 일시정지 창을 덮어도 `PausePopup.OnClosed()`는 호출되지 않는다. 설정창을 닫아 일시정지 창이 다시 보일 때도 `OnOpened()`가 다시 실행되지 않는다.

GM은 다음과 같이 기존 배율을 보관한다.

```csharp
public bool IsPaused { get; private set; }

private float previousTimeScale = 1f;

public void Pause()
{
    if (IsPaused)
    {
        return;
    }

    previousTimeScale = Time.timeScale;
    IsPaused = true;
    Time.timeScale = 0f;
}

public void Resume()
{
    if (!IsPaused)
    {
        return;
    }

    IsPaused = false;
    Time.timeScale = previousTimeScale;
}
```

1.5배속에서 일시정지했다면 재개 후 다시 1.5배속으로 돌아간다. GM 파괴 시에도 `Resume()`을 호출한다. 현재 정지는 `PausePopup`이 스택에 등록된 시점부터 시작하므로 Addressables 로딩 중에는 게임이 계속 진행될 수 있다.

## 7. 팝업 닫기와 입력 복구

### 7.1. 닫기 요청 두 종류

```csharp
public bool ClosePopup(PopupUI popup)
{
    if (popupStack.Count == 0 || popupStack.Peek().popup != popup)
    {
        return false;
    }

    return ClosePopup();
}

public bool ClosePopup()
{
    if (openingPopup != null || popupStack.Count == 0)
    {
        return false;
    }

    CloseTopPopup();
    return true;
}
```

- 닫기 버튼은 `ClosePopup(this)`를 호출한다. 요청한 객체와 최상단 객체가 다르면 거부하므로 하단 팝업의 늦은 요청으로 다른 창이 닫히지 않는다.
- 뒤로가기는 `ClosePopup()`을 호출한다. 현재 최상단 팝업 하나가 대상이다. 생성 중이거나 스택이 비어 있으면 닫지 않는다.

### 7.2. 제거와 리소스 해제

```csharp
private void CloseTopPopup()
{
    ReleaseTopPopup();

    if (popupStack.Count > 0)
    {
        popupStack.Peek().popup.SetInteractable(true);
    }
}

private void ReleaseTopPopup()
{
    var entry = popupStack.Pop();
    openedPopupAddresses.Remove(entry.address);

    if (entry.popup != null)
    {
        try
        {
            entry.popup.OnClosed();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }

        entry.popup.gameObject.SetActive(false);
    }

    if (entry.handle.IsValid())
    {
        Addressables.Release(entry.handle);
    }
}
```

`ReleaseTopPopup()`이 항목을 꺼낸 직후 주소를 집합에서 제거하고 `OnClosed()`를 실행한다. 닫힘 처리에서 예외가 발생해도 기록한 뒤 객체 비활성화와 핸들 해제를 계속한다. 이후 `CloseTopPopup()`이 남은 최상단 팝업의 입력을 복구한다.

## 8. 씬 전환과 전체 정리

```csharp
public void ClearPopup()
{
    openingPopup?.Cancel();

    while (popupStack.Count > 0)
    {
        ReleaseTopPopup();
    }

    popupScene = default;
}
```

`Stack.Clear()`만 호출하면 저장된 항목을 잃어버린다. 그러면 각 팝업의 `OnClosed()`와 핸들 해제도 누락된다. 따라서 먼저 진행 중인 생성을 취소하고, 스택이 빌 때까지 `ReleaseTopPopup()`을 호출한다. 일반 닫기, `OnOpened()` 실패 복구, 전체 정리 모두 같은 `Remove()`를 거치므로 별도의 집합 초기화 없이 같은 주소를 다시 열 수 있다. 전부 제거할 때는 중간에 하단 팝업의 입력을 복구할 필요가 없다.

`HandleSceneUnloaded()`는 종료된 씬이 `popupScene`과 일치하면 `ClearPopup()`을 호출한다. `UIManager.OnDestroy()`에서도 같은 정리 경로를 사용한다. 예를 들어 설정창과 일시정지 창이 함께 열려 있다면 설정창을 먼저 제거하고 일시정지 창을 제거할 때 게임 시간을 복구한다.

## 9. Command Stack과의 차이

이 시스템이 보관하는 것은 현재 열려 있는 화면이다. 설정창을 닫으면 그 아래에 유지 중이던 일시정지 창의 입력만 복구하면 된다. 팝업 열기 명령을 별도 이력으로 저장하면 버튼 닫기, 뒤로가기, 씬 정리 때 두 기록을 맞춰야 한다.

반면 워크벤치에서 모듈 장착을 취소하려면 장착 전 슬롯과 인벤토리, 소비한 행동력 등을 복원해야 한다. 이런 작업 이력에는 Command 기반 Undo/Redo를 별도로 검토할 수 있다.

## 10. 검증 결과와 남은 확인 사항

주소 집합을 추가한 뒤 Unity 플레이 모드에서 다음 동작을 확인했다.

- 일시정지 창 위에 설정창을 연 상태에서 두 주소 모두 중복 요청이 거부됐다.
- 설정창을 닫은 뒤 같은 주소로 다시 열 수 있었다.
- `ClearPopup()` 이후 두 팝업을 모두 다시 열 수 있었다.

생성 실패 및 취소, `OnOpened()` 예외 경로는 코드로 확인했으며 플레이 모드에서 별도로 재현하지 않았다.

커밋 `2b42e49`에서 진행한 Unity 플레이 모드 검증 결과다. 뒤로가기는 `UIManager.HandleBack()`을 직접 호출해 확인했다.

| 항목 | 결과 |
|---|---|
| Unity 스크립트 컴파일 | 성공 |
| 1.5배속에서 PausePopup 생성 후 정지 | 성공 |
| 정지 상태에서 SettingPopup 생성 | 성공 |
| 첫 번째 뒤로가기로 설정창 제거 후 정지 유지 | 성공 |
| 두 번째 뒤로가기로 일시정지 창 제거 후 1.5배속 복구 | 성공 |
| 다시 일시정지한 뒤 ClearPopup 호출 시 배율 복구 | 성공 |
| 실제 전투의 적 공격·발사체·턴 전환 중 정지 | 미검증 |
| Android 기기의 버튼 및 뒤로가기 제스처 | 미검증 |

`Time.timeScale = 0`은 게임 시간에 의존하는 연출을 멈춘다. `UniTask.Yield()` 이후의 코드나 시간과 무관한 조건 검사는 계속 진행될 수 있다. 실제 전투에서는 정지 중 피해 적용, 버프 만료, 턴 수 증가가 발생하지 않는지 별도로 확인해야 한다.
