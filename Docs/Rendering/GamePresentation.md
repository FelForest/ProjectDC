# 씬 전환 후 UI 카메라와 효과음의 수명

타이틀에서 게임으로 넘어가면 메인 카메라가 바뀐다. 반면 팝업 카메라와 효과음 관리자는 [GameManager 프리팹](../../Assets/Prefabs/GameManager.prefab)에 남는다. 씬별로 다시 연결할 대상과 재생이 끝날 때 돌려줄 대상의 수명이 다르다.

[목차](../README.md) · [씬 전환](../Architecture/SceneTransition.md) · [설정 저장](../Data/SettingsPersistence.md)

## UI 카메라 연결

[GameManager](../../Assets/_Scripts/Manager/GameManager.cs)는 컨트롤러의 SetupAsync 전에 [UIManager.RegisterUICameras](../../Assets/_Scripts/Manager/UIManager.cs)를 호출한다. [TitleScene](../../Assets/Scene/TitleScene.unity)의 카메라 유형 값은 0이고 공용 프리팹의 두 카메라는 1이다. 실제 등록 순서는 아래와 같다.

```csharp
stack.Remove(popupCamera);
stack.Remove(tooltipCamera);

stack.Add(popupCamera);
stack.Add(tooltipCamera);
```

기존 등록을 각각 한 번 지우고 팝업 다음에 툴팁을 넣는다. 정상적인 재등록에서는 같은 카메라가 계속 쌓이지 않는다. 메인 카메라나 스택이 없으면 오류를 기록하고 이 메서드만 종료한다. 씬 초기화까지 자동 중단하지 않으므로 UI 가림이나 누락이 있다면 씬 진입 성공 여부와 카메라 스택을 따로 확인한다.

## 효과음 풀과 활성 목록

[SoundManager](../../Assets/_Scripts/Manager/SoundManager.cs)는 Setup에서 설정을 적용한 후 ObjectPool<AudioSource>를 구성한다. 재생 중인 소스는 activeEffects에 따로 보관한다.

| 시점 | 처리 |
|---|---|
| 대여 | 원본 음량 × 효과음 설정값을 적용하고 활성 집합에 넣어 켠다. |
| 재생 | PlayOneShotSound에서 clip을 지정하고 Play를 호출한다. |
| 설정 변경 | AudioListener.volume을 바꾸고 활성 소스의 개별 배율을 다시 계산한다. |
| 재생 종료 | isPlaying이 거짓이 되면 반환한다. 집합에서 제거하고 Stop, clip 해제, 비활성화를 수행한다. |
| 매니저 파괴 | destroyCancellationToken으로 대기를 취소하고 반환 호출을 생략한다. |

**면접 질문 — 왜 활성 집합이 별도로 필요한가?** 대여 중인 소스에도 새 음량을 반영하기 위해서다. 현재 재생 중인 소스 n개를 순회하는 비용은 O(n)이다. 재생 완료는 isPlaying으로 판정하므로 별도 오디오 정지 기능을 연결한다면 일시정지를 종료로 처리하는지도 점검해야 한다.

## 씬 연결과 검증 한계

`c6d9c23`은 공통 초기화에 효과음 풀을 연결한 기록이다. `2b42e49`의 공용 프리팹에서 audioSourcePrefab은 fileID 0이고 [BootstrapScene](../../Assets/Scene/BootstrapScene.unity)에서도 해당 필드 재지정을 찾지 못했다. PlayOneShotSound의 외부 호출도 프로젝트 C#과 씬·프리팹의 직렬화된 메서드 이름에서 확인되지 않았다. 현재 구성에서는 풀 생성만으로 재생이 검증되지 않는다. 유효한 클립으로 첫 대여를 시도하면 원본 참조가 필요하다.

카메라 연결과 음향 관리 코드는 정적 부분 검증, 효과음 재생 연동은 미완성으로 기록한다. 별도 전투 VFX와 카메라 흔들림을 완성된 사례로 분류할 근거도 부족하다. 실제 확인할 항목은 씬 왕복 후 카메라 순서, 모바일 화면 비율별 팝업 표시, 동시 재생 중 음량 변경과 소스 반환이다.
