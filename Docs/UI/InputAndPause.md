# 뒤로가기 한 번에 어느 화면이 닫히는가

전투를 1.5배속으로 진행하다 일시정지 창 위에 설정창을 열었다고 하자. 뒤로가기를 처음 누르면 설정창만 닫혀야 한다. 두 번째 입력으로 일시정지 창까지 닫힐 때 원래 배속을 복구한다.

[목차](../README.md) · [UI 생성과 해제](UIManagement.md) · [팝업 스택과 테스트 기록](../PopupStack.md)

## 입력을 세 단계에서 판단하는 이유

1. [InputManager](../../Assets/_Scripts/Manager/InputManager.cs)는 Setup에서 Back 액션을 한 번 생성한다. 바인딩은 `<Keyboard>/escape`다. performed를 OnBackPressed로 전달한다. 활성 상태면 즉시 Enable하고 이후 OnEnable과 OnDisable에서 전환한다. 파괴 시 콜백을 제거하고 Dispose한다.
2. [GameManager](../../Assets/_Scripts/Manager/GameManager.cs)는 초기화된 대표 인스턴스에서 이벤트를 구독하고 비활성화 시 해제한다. 씬 로딩 또는 씬 초기화 중이면 UI로 전달하지 않는다.
3. [UIManager](../../Assets/_Scripts/Manager/UIManager.cs)는 아래 표에서 먼저 일치하는 규칙 하나만 실행한다.

| 순서 | 조건 | 동작 |
|---|---|---|
| 1 | openingPopup이 존재 | 생성 중 입력 무시 |
| 2 | 스택에 화면이 있음 | 최상단 하나를 닫고 반환 |
| 3 | 빈 스택이고 GameScene | 일시정지 팝업 생성 요청 |
| 4 | 그 외 | 아무 작업도 하지 않음 |

예를 들어 타이틀에서도 설정창은 닫을 수 있다. 빈 타이틀 화면에서는 이 경로로 종료 명령이 실행되지 않는다.

## 일시정지의 시작과 끝

[PausePopup](../../Assets/_Scripts/UI/PopupUI/PausePopup.cs)은 스택 등록 후 OnOpened에서 Pause를 호출한다. [프리팹](../../Assets/Prefabs/UI/Popup/PausePopup.prefab)의 계속 버튼은 ClosePopup(this)를 요청한다. 자신이 최상단일 때만 닫을 수 있다. [PopupUI](../../Assets/_Scripts/UI/PopupUI/PopupUI.cs)의 SetInteractable은 CanvasGroup의 interactable과 blocksRaycasts를 함께 바꾼다.

| 동작 | 스택 아래 → 위 | 입력 가능한 팝업 | 예상 timeScale |
|---|---|---|---|
| 시작 | 비어 있음 | 없음 | 1.5 |
| 정지 창 열기 완료 | 정지 | 정지 | 0 |
| 설정 열기 완료 | 정지 → 설정 | 설정 | 0 |
| 뒤로가기 | 정지 | 정지 | 0 |
| 뒤로가기 | 비어 있음 | 없음 | 1.5 |

GameManager.Pause에서 상태를 기록하는 부분이다. 이미 정지 중이면 이 코드에 도달하기 전에 반환한다.

```csharp
previousTimeScale = Time.timeScale;
IsPaused = true;
Time.timeScale = 0f;
```

### 면접 질문 — 설정창을 닫을 때 게임이 재개되지 않는 이유는?

하단 팝업의 입력이 복구되어도 OnOpened가 다시 호출되지는 않는다. 정지 해제는 PausePopup.OnClosed가 담당한다. ClearPopup도 각 항목을 꺼내 OnClosed를 호출하므로 전체 정리에서도 원래 배속을 복구할 수 있다. IsPaused는 단일 플래그라 서로 독립적인 여러 정지 요청의 개수를 관리하지 않는다.

## 확인한 범위와 재현 절차

구현 완료 · 부분 검증. [기존 기록](../PopupStack.md)에 따르면 `2b42e49`에서 UIManager.HandleBack을 직접 호출해 위 배속 변화와 전체 정리를 확인했다. 이번에는 작업 사본의 이벤트 연결 및 분기를 정적으로 대조했다. 미커밋 HashSet 변경 이후 플레이 모드를 다시 실행하지 않았다.

- 실제 입력 검증은 GameScene에서 Escape를 눌러 위 표를 재현하고 팝업 생성 중 연속 입력으로 추가 창이 생기는지 확인한다. Android 시스템 버튼과 제스처는 실기기에서 별도로 확인한다.
- 전투 검증은 적 타격 직전, 발사체 이동 중, 턴 경계에서 각각 정지한다. 정지 전후 체력·턴 번호·버프 지속시간을 대조한다. 시간 배율만으로 프레임 단위 비동기 작업까지 중단된다고 판단할 수 없다.
