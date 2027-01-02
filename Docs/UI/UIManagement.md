# Addressables로 생성한 UI의 수명 관리

타이틀에서 설정창을 열면 타이틀 버튼은 그대로 남고 설정창만 따로 닫힌다. 두 화면은 같은 로더를 사용하지만 해제 시점은 다르다. [UIManager](../../Assets/_Scripts/Manager/UIManager.cs)는 생성한 컴포넌트와 핸들을 한 쌍으로 넘겨 호출자가 수명을 관리하도록 한다.

[목차](../README.md) · [씬 전환](../Architecture/SceneTransition.md) · [팝업 스택](../PopupStack.md)

## 주소에서 화면까지

[주소 상수](../../Assets/_Scripts/General/Constants.cs)와 [UI 그룹](../../Assets/AddressableAssetsData/AssetGroups/UI.asset)의 주소를 대조하고 각 등록 GUID를 프리팹 메타 파일과 연결했다.

| 호출 위치 | 주소 | 대상 |
|---|---|---|
| [TitleSceneController](../../Assets/_Scripts/Scene/TitleSceneController.cs) | UI/TitleUI | [TitleUI](../../Assets/Prefabs/UI/Main/TitleUI.prefab) |
| [TitleUI](../../Assets/_Scripts/UI/UIMain/TitleUI.cs), PausePopup | UI/Popup/Setting | [SettingPopup](../../Assets/Prefabs/UI/Popup/SettingPopup.prefab) |
| UIManager.HandleBack | UI/Popup/Pause | [PausePopup](../../Assets/Prefabs/UI/Popup/PausePopup.prefab) |

메인 화면은 부모 없이 생성한다. 팝업은 [GameManager 프리팹](../../Assets/Prefabs/GameManager.prefab)의 popupTransform 아래에 생성한다. 씬 전환 시 RegisterUICameras는 기존 스택에서 두 카메라를 제거하고 팝업, 툴팁 순으로 다시 추가한다. 팝업 루트 Canvas가 ScreenSpaceCamera일 때만 popupCamera를 지정한다.

## 로더가 책임지는 구간

다음은 LoadUIAsync의 두 발췌다. 호출 전 취소 검사와 중간 검증은 생략했다.

```csharp
AsyncOperationHandle<GameObject> handle =
    Addressables.InstantiateAsync(address, parent, trackHandle: false);
```

```csharp
GameObject instance = await handle.ToUniTask(
    cancellationToken: token,
    autoReleaseWhenCanceled: false);
```

생성 완료 후 취소를 확인하고 인스턴스 자체에서 T를 찾는다. 자식에만 컴포넌트가 있으면 실패한다. [UIBase](../../Assets/_Scripts/UI/UIBase.cs)의 SetupAsync까지 기다리고 취소를 다시 확인한 다음 (ui, handle)을 반환한다. TitleUI는 이 단계에서 버튼을 연결하고 이어하기 가능 여부를 결정한다.

| 경계 | 핸들 관리 주체 | 정리 조건 |
|---|---|---|
| 요청 전 취소 | 없음 | 생성 요청 전 예외 |
| 생성 대기부터 초기화까지 | LoadUIAsync | 취소·타입 불일치·초기화 예외 시 유효한 핸들을 Release하고 재전파 |
| 메인 화면 준비 성공 | currentUIHandle | 다음 화면 준비 성공, 소속 씬 언로드 또는 매니저 파괴 |
| 팝업 반환 직후 | OpenPopupAsync 지역 변수 | 등록 전 실패 시 finally에서 해제 |
| 스택 등록 후 | 스택 항목 | 닫기·전체 정리 시 ReleaseTopPopup에서 해제 |

### 면접 질문 — 새 메인 화면 로드가 실패하면 이전 화면은 어떻게 되는가?

OpenMainUIAsync는 로드가 성공한 다음에 ReleaseMainUI를 호출한다. 따라서 교체 요청 자체의 로드 실패로 기존 화면을 해제하지 않는다. 별도의 씬 언로드는 여전히 이전 화면을 해제할 수 있다. 이 방식은 교체 순간 두 인스턴스가 함께 존재할 수 있다. 메인 화면에는 팝업과 같은 동시 요청 차단 필드가 없어 중첩 요청 시 완료 순서를 확인해야 한다.

## 검증 범위

구현 완료 · 부분 검증. 비동기 로드 도입 기록은 `4b459b5`, 조사 기준은 `2b42e49`와 UIManager 작업 사본이다. 주소·스크립트·프리팹 및 해제 분기를 정적으로 대조했다. SetupSetting, SetupLoading, SetupTooltip은 주석만 있어 별도 초기화 기능으로 집계하지 않았다.

플레이 모드에서는 정상 교체, 잘못된 주소, 생성 중 취소, 씬 언로드를 각각 재현해 CurrentUI, 남은 인스턴스와 핸들 해제 횟수를 함께 확인해야 한다. 취소 요청으로 실제 생성 작업까지 즉시 중단된다고 가정하지 않는다.
