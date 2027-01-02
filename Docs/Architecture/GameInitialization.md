# 게임 초기화와 이어하기 버튼

게임을 켜면 타이틀의 이어하기 버튼은 저장된 모험을 사용할 수 있는지 알아야 한다. DeadCylinder는 타이틀 로드를 먼저 요청하고, 저장 데이터를 읽는 동안 씬 활성화를 보류한다. 버튼은 파일을 직접 읽지 않고 준비된 `RunData`를 확인한다.

[기술 문서 목차](../README.md) · [다음 장 — 씬 전환](SceneTransition.md)

## 시작점을 결정하는 세 가지 조건

1. [빌드 설정](../../ProjectSettings/EditorBuildSettings.asset)에서 OutdoorsScene은 비활성이고 첫 활성 씬은 [BootstrapScene](../../Assets/Scene/BootstrapScene.unity)이다.
2. 해당 씬의 프리팹 GUID는 [GameManager 프리팹](../../Assets/Prefabs/GameManager.prefab)과 일치한다. 프리팹에는 다섯 매니저 참조와 [GameDatabase](../../Assets/Data/GameDatabase.asset)가 직렬화되어 있다.
3. [GameManager](../../Assets/_Scripts/Manager/GameManager.cs)의 `Awake → Setup`은 [Singleton<T>](../../Assets/_Scripts/General/Singleton.cs)의 등록을 먼저 수행한다. 다른 인스턴스가 있으면 기반 클래스가 중복 GameObject를 파괴하도록 예약하고, 파생 클래스가 `Instance != this` 검사로 후속 작업을 중단한다. 같은 객체의 재호출은 `isInitialized`로 막는다.

GameManager는 소속 씬 이름을 먼저 판정하고 `DontDestroyOnLoad`를 호출한다. 공통 초기화 후 최초 소속 씬이 Bootstrap일 때만 `BootstrapAsync`를 시작한다. 에디터에서 다른 씬을 직접 실행하면 이 경로를 건너뛸 수 있다.

## 공통 초기화 순서

`InitializeGame`의 실제 호출 순서다. 앞뒤 순서만으로 모든 객체가 직전 객체에 의존한다고 해석할 수는 없다.

| 순서 | 호출 | 확인할 책임 |
|---|---|---|
| 1 | saveManager.Setup() | 저장 시스템 준비 |
| 2 | settingManager.Setup(saveManager.LoadSettings()) | 읽은 설정을 초기값으로 전달 |
| 3 | soundManager.Setup() | 사운드 초기화 |
| 4 | Database.Setup() | 공용 게임 데이터 준비 |
| 5 | uiManager.Setup() | UI 초기화 |
| 6 | inputManager.Setup() | 입력 초기화 |

설정은 이 단계에서 읽는다. 모험 데이터는 다음 비동기 경로에서 읽는다. 이 구분 덕분에 어느 데이터가 준비돼야 화면을 활성화할 수 있는지 추적할 수 있다.

## 타이틀 활성화 시점

```mermaid
sequenceDiagram
    participant G as GameManager
    participant U as Unity
    participant S as SaveManager
    G->>G: NextFrame 대기
    G->>U: LoadSceneAsync(Title, Single)
    G->>U: allowSceneActivation = false
    G->>S: LoadRunAsync(token)
    S-->>G: RunSaveData 또는 null
    G->>G: 취소 검사 후 RunData 대입
    G->>U: finally에서 활성화 허용
    U-->>G: sceneLoaded
    G->>G: 씬별 초기화 시작
```

위 흐름은 정상 반환 경로다. [SaveManager](../../Assets/_Scripts/Manager/SaveManager.cs)는 읽은 값이 없으면 null을 반환한다. 유효성 검사에 실패하면 오류를 기록하고 null을 반환한다. [TitleUI](../../Assets/_Scripts/UI/UIMain/TitleUI.cs)는 다음 한 줄로 버튼 상태를 정한다.

```csharp
loadGameButton.interactable = GameManager.Instance.RunData != null;
```

### 면접 질문 — 저장 데이터를 읽는 도중 취소되면 타이틀은 어떻게 되는가?

로드 작업을 얻은 뒤에는 내부 `finally`가 활성화 제한을 해제한다. 토큰이 취소되면 새 데이터를 대입하기 전에 중단할 수 있지만, 이미 시작한 씬 로드는 계속될 수 있다. 정상 경로에서만 이후의 `await titleLoad`까지 진행한다. 로드 요청 자체가 null이면 별도로 예외를 기록한다.

이 구조는 저장 결과가 준비될 때까지 화면 진입을 늦춘다. 실제 로딩 시간 단축 여부는 측정하지 않았다.

## 검증 기록

- 구현 상태는 위 초기화 경로 기준 구현 완료, 검증 상태는 부분 검증이다. 기준은 `2b42e49`이며 도입 기록은 `32bc691`이다.
- 정적으로 빌드 설정, 프리팹과 데이터 GUID, 초기화 순서, null 처리, 버튼 조건을 대조했다.
- 플레이 모드에서 저장 없음·유효한 저장·유효성 실패를 각각 준비하고 Bootstrap부터 실행한다. 예상 버튼 상태는 비활성·활성·비활성이다. 읽기 중 종료와 씬 직접 실행도 별도 확인 대상이다.
