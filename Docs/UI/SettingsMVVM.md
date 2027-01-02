# 설정창에서 편집값과 적용값을 분리하는 방법

효과음 슬라이더를 낮추고 일반 탭으로 이동해도 편집한 값은 남아야 한다. 반대로 적용하지 않고 창을 닫았다면 다음에 열 때는 기존 설정을 표시해야 한다. 이 두 동작을 구분하는 기준은 탭의 활성 상태와 팝업 인스턴스의 수명이다.

[목차](../README.md) · [팝업 관리](../PopupStack.md)

## 탭마다 누가 값을 소유하는가

| 참여 객체 | 책임 |
|---|---|
| [SettingPopup](../../Assets/_Scripts/UI/PopupUI/SettingPopup.cs) | 탭 구성 검증, 선택 상태, 전체 적용과 닫기 |
| [GeneralTabView와 GeneralTabViewModel](../../Assets/_Scripts/UI/PopupUI/SettingTabView/GeneralTabView.cs) | 언어·배속 선택과 흔들림·진동 토글의 표시 및 편집 |
| [AudioTabView와 AudioTabViewModel](../../Assets/_Scripts/UI/PopupUI/SettingTabView/AudioTabView.cs) | 슬라이더 세 개와 편집 중인 음량 |
| [SettingManager](../../Assets/_Scripts/Manager/SettingManager.cs) | 적용된 SettingsData 검증과 보관, 음량 적용, 저장 요청 |

두 ViewModel은 각 View와 같은 파일에 선언된 일반 C# 클래스다. 생성 시 SettingManager.Instance.Settings에서 값을 읽는다. Unity 위젯 참조는 View에 남지만 ViewModel이 싱글턴에 직접 접근하므로 별도 테스트에서는 매니저 의존성을 고려해야 한다.

## 효과음 슬라이더를 움직이면

```mermaid
sequenceDiagram
    participant V as AudioTabView
    participant VM as AudioTabViewModel
    participant P as SettingPopup
    participant M as SettingManager
    V->>VM: onValueChanged → SetSFXVolume
    VM->>VM: Clamp01 및 변경 판정
    VM-->>V: OnChanged → Refresh
    V->>V: SetValueWithoutNotify
    P->>V: 적용 버튼으로 Apply
    V->>VM: Apply
    VM->>M: SetVolume
    P->>M: 모든 탭 적용 후 SaveSettings
```

Refresh가 슬라이더 값을 다시 쓸 때 알림을 생략해 입력 콜백의 재호출을 피한다. 일반 탭의 드롭다운과 토글도 같은 원칙을 따른다. 편집과 적용이 분리되어 슬라이더를 움직일 때마다 저장하지 않는다.

## 숨김과 구독 해제를 나눈 이유

[SettingTabView](../../Assets/_Scripts/UI/PopupUI/SettingTabView/SettingTabView.cs)의 Hide는 GameObject를 비활성화한다. 팝업은 처음에 모든 탭을 Setup하므로 한 번도 선택하지 않은 탭도 구독을 보유할 수 있다. Unbind에서는 저장해 둔 탭별 클릭 대리자를 제거하고 모든 View의 Release를 호출한다. Release는 bound를 검사하므로 이후 OnDestroy에서 다시 호출돼도 중복 해제를 피한다.

### 면접 질문 — 설정창에서 닫기와 적용은 어떻게 다른가?

다음은 SettingPopup.ApplySettings 본문이다.

```csharp
foreach (SettingTab tab in tabs)
{
    tab.view.Apply();
}

SettingManager.Instance.SaveSettings();
```

적용은 숨긴 탭까지 순회하며 창을 닫지 않는다. 닫기는 ClosePopup(this)만 요청한다. 따라서 적용 후 추가로 편집하고 닫으면 마지막 적용값이 다음 인스턴스의 초기값이 된다. 탭별 적용은 순차적이며 도중 예외가 발생했을 때 앞선 변경을 되돌리는 처리는 없다.

## 프리팹과 검증 범위

[설정 프리팹](../../Assets/Prefabs/UI/Popup/SettingPopup.prefab)의 기본 탭은 General이고 General, Audio, Graphics가 등록되어 있다. Control은 열거형에만 있고 [GraphicsTabView](../../Assets/_Scripts/UI/PopupUI/SettingTabView/GraphicsTabView.cs)의 Bind와 Unbind는 비어 있다. ValidateTabs는 타입·버튼·뷰 중복을 거절하며 기본 탭이 없을 때 첫 탭을 선택한다.

일반·오디오 편집 흐름은 구현 완료, 그래픽은 구현 중이다. `2b42e49` 기준 코드와 프리팹을 부분 검증했다. 플레이 모드에서는 음량 편집 → 탭 왕복 → 미적용 닫기와 적용 후 닫기를 비교하고, 재개방 시 값과 클릭당 콜백 횟수를 확인해야 한다.
