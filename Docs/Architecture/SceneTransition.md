# 씬 로드와 게임 진입의 경계

선술집에서 시작 버튼을 누르면 선택한 캐릭터로 새 모험을 저장하고 게임 씬을 연다. 이어하기도 같은 씬을 열지만 전투나 보상이 진행 중일 수 있다. 공통 전환은 GameManager가 맡고, 저장 지점에 따른 진입 처리는 GameSceneController가 맡는다.

[이전 장 — 게임 초기화](GameInitialization.md) · [기술 문서 목차](../README.md)

## 전환 요청과 저장 시점

[GameManager](../../Assets/_Scripts/Manager/GameManager.cs)의 일반 전환 경로를 기준으로 정리했다. 최초 타이틀 로드는 별도 BootstrapAsync 경로다.

| 요청 | 조건과 부수 효과 | 목적지 |
|---|---|---|
| StartNewGame | 새 모험을 구성할 화면으로 이동 | Saloon |
| StartRun | 데이터가 있고 SaveRun이 성공해야 RunData를 갱신하고 이동 | Game |
| ContinueGame | RunData가 없으면 중단 | Game |
| SaveAndExit | RunData가 있어야 하며 추가 저장 호출 없이 마지막 체크포인트 유지 | Title |

따라서 종료 직전의 임의 상태까지 복구된다고 설명할 수 없다. 실제 복원 범위는 마지막 저장 이벤트에 달려 있다.

## 두 종류의 대기 상태

| 필드 | 설정 구간 | 차단 대상 |
|---|---|---|
| isLoadingScene | 일반 LoadSceneAsync 시작부터 Unity 로드 작업의 finally까지 | 중복 전환, 뒤로가기 |
| sceneSetupCts | 컨트롤러 초기화 시작부터 해당 작업의 finally까지 | 중복 전환, 뒤로가기 |

`sceneLoaded` 콜백은 `InitializeSceneAsync(controller).Forget()`으로 초기화를 시작한다. 로드 작업은 컨트롤러의 비동기 준비를 직접 기다리지 않는다. 두 구간은 겹칠 수 있으며 한쪽만 끝나도 다른 쪽이 남아 있으면 전환과 뒤로가기를 거절한다. StartRun은 저장하기 전에도 이 조건을 확인한다.

## 씬별 준비와 진입

[SceneController](../../Assets/_Scripts/Scene/SceneController.cs)는 카메라와 두 메서드를 제공한다. GameManager는 Single 로드만 처리하며 이전 초기화를 취소한 뒤 루트 GameObject의 컨트롤러를 찾는다. 없으면 그대로 반환하고 둘 이상이면 오류를 기록하고 반환한다. 자식에만 배치하면 검색되지 않는다.

```mermaid
flowchart TD
    A[Single 씬 로드 알림] --> B[기존 초기화 취소]
    B --> C{루트 컨트롤러 수}
    C -->|0| D[종료]
    C -->|2 이상| E[오류 기록 후 종료]
    C -->|1| F[연결 토큰 생성 및 UI 카메라 등록]
    F --> G[SetupAsync 대기]
    G --> H{토큰 취소 여부}
    H -->|계속| I[Enter]
    H -->|취소| J[정리]
    I --> J
```

| 씬과 코드 | SetupAsync | Enter |
|---|---|---|
| [Title](../../Assets/Scene/TitleScene.unity) · [컨트롤러](../../Assets/_Scripts/Scene/TitleSceneController.cs) | TitleUI의 OpenMainUIAsync 완료 대기 | 빈 구현 |
| [Saloon](../../Assets/Scene/SaloonScene.unity) · [컨트롤러](../../Assets/_Scripts/Scene/SaloonSceneController.cs) | 시작 버튼 리스너를 제거한 뒤 재등록 | 빈 구현 |
| [Game](../../Assets/Scene/GameScene.unity) · [컨트롤러](../../Assets/_Scripts/Scene/GameSceneController.cs) | 런 검사, 풀·플레이어·모듈·생성기·맵·HUD·보상 초기화, 저장 이벤트 연결 | SavePoint별 복원 |

Saloon은 시작 클릭 시 선택한 플레이어가 있어야 RunDataFactory.CreateNewRun을 호출한다. 컨트롤러가 파괴될 때 리스너를 제거한다. Game과 Saloon의 준비 메서드는 현재 동기 작업 후 UniTask.CompletedTask를 반환한다.

Game의 Enter는 Map이면 추가 작업을 생략하고 Battle이면 CurrentRoomId로 RestoreRoom을 호출한다. Reward이면 RestoreReward로 분기한다. 지원하지 않는 값은 예외를 발생시킨다.

## 취소와 실패 처리

GameManager는 OnEnable에서 씬 로드와 뒤로가기 이벤트를 구독하고 OnDisable에서 해제하며 진행 중인 씬 초기화를 취소한다. 초기화 토큰은 컨트롤러와 GameManager 양쪽의 파괴 토큰에 연결된다. SetupAsync가 반환한 뒤에도 취소 여부를 검사해 오래된 화면의 Enter 호출을 막는다.

**이전 작업이 늦게 종료되면 새 작업의 입력 차단이 풀릴 수 있는가?** 다음은 GameManager.InitializeSceneAsync의 finally 내부 발췌다.

```csharp
if (sceneSetupCts == cts)
{
    sceneSetupCts = null;
}
```

현재 필드가 자신이 만든 토큰 소스를 가리킬 때만 비운다. 소스 자체의 폐기는 각 호출의 using 선언이 담당한다. 예외가 발생하면 로그를 남기며, 해당 메서드에는 이미 실행한 초기화를 되돌리거나 이전 씬으로 복귀하는 처리가 없다. 이는 실패 시 확인할 위험이다.

## 검증 기록

- 기준 `2b42e49`. 초기화 책임 이전 기록은 `d0674e0`이다. 위 전환 경로는 구현 완료, 검증은 부분 검증이다.
- 세 씬의 스크립트 GUID와 연결된 GameObject의 Transform을 추적해 모두 부모가 없는 루트임을 확인했다. 전환 조건과 정리 코드는 정적으로 대조했다.
- 플레이 모드에서 시작 버튼 연타, 타이틀 UI 로드 중 뒤로가기, 초기화 중 컨트롤러 파괴를 확인해야 한다. 예상 결과는 중복 전환 거절, 준비 중 뒤로가기 무시, 취소된 화면의 Enter 생략이다. 체크포인트별 실제 복원은 저장 문서에서 검증한다.
