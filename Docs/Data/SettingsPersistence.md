# 설정을 저장한 뒤 실제로 달라지는 값

설정창을 다시 열었을 때 음량 슬라이더가 이전 위치에 있는지와 실제 소리가 달라지는지는 별개의 검증 항목이다. 이 문서는 [설정창의 편집과 적용](../UI/SettingsMVVM.md) 이후부터 다음 실행까지를 다룬다.

[목차](../README.md) · [초기화 순서](../Architecture/GameInitialization.md)

## 적용한 값을 한곳에 모으는 과정

[SettingsData](../../Assets/_Scripts/SaveData/SettingsData.cs)는 구조체다. [SettingManager](../../Assets/_Scripts/Manager/SettingManager.cs)는 각 탭에서 현재 구조체를 복사해 담당 필드만 수정하고 검증한 결과를 다시 Settings에 대입한다. 예를 들어 SetVolume의 본문은 다음과 같다.

```csharp
SettingsData data = Settings;
data.MasterVolume = master;
data.BGMVolume = bgm;
data.SFXVolume = sfx;
Settings = ValidateSettings(data);

SoundManager.Instance.ApplyVolume(Settings);
```

일반 탭을 먼저 적용했다면 위 복사본에도 그 변경이 포함된다. 모든 탭이 끝나면 [SaveManager](../../Assets/_Scripts/Manager/SaveManager.cs)가 [설정 키](../../Assets/_Scripts/General/Constants.cs)별로 기록한 뒤 PlayerPrefs.Save를 호출한다. 모험 체크포인트와 저장소가 분리되어 있다.

| 값 | 저장 형식과 기본값 | 적용 전 검증 | 확인한 소비 경로 |
|---|---|---|---|
| MasterVolume | float, 1 | 0~1 | AudioListener.volume |
| SFXVolume | float, 1 | 0~1 | 효과음 원본 볼륨에 배율 곱하기 |
| BGMVolume | float, 1 | 0~1 | 저장·화면 복원까지 확인 |
| Language | string, ko | 공백이면 기본값 | 언어 선택 상태까지 확인 |
| BattleSpeed | float, 1 | 1, 1.5, 2 외에는 기본값 | 배속 선택 상태까지 확인 |
| ScreenShake, Vibration | 각각 int, 기본 켜짐 | bool을 1 또는 0으로 저장 | 토글 상태까지 확인 |

다음 실행에서는 LoadSettings가 기본값을 바탕으로 키별 값을 읽고 SettingManager.Setup이 검증한다. 이후 [SoundManager](../../Assets/_Scripts/Manager/SoundManager.cs)가 초기화되며 ApplyVolume을 호출한다. 공백이 아닌 미지원 언어 코드까지 ValidateSettings가 걸러내지는 않는다.

### 면접 질문 — 적용 후 디스크 기록에 실패하면 무엇이 남는가?

음량 반영은 PlayerPrefs.Save보다 먼저 실행된다. 현재 SaveSettings는 호출자에게 성공 여부를 반환하지 않는다. 따라서 현재 소리가 바뀐 사실만으로 재시작 후 유지까지 입증할 수 없다.

## 검증 기록

`2b42e49` 기준 일곱 필드의 저장·로드 경로는 구현 완료, 실제 게임 반영은 부분 검증이다. 일반 옵션과 BGM의 런타임 소비는 조사한 코드에서 확인하지 못했다. 일시정지 테스트의 1.5배속은 설정창 배속 적용의 증거로 사용하지 않는다.

플레이 모드 검증은 마스터를 고정하고 효과음만 변경해 같은 효과음을 비교한다. 그 뒤 재시작해 슬라이더와 실제 소리를 각각 기록한다. BGM과 전투 속도는 별도 재생·전투 조건에서 확인해야 한다.
