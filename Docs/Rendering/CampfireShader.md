# 모닥불의 모양과 두 조명이 함께 일렁이는 원리

타이틀 화면의 불꽃과 주변 밝기가 각자 난수를 뽑으면 불꽃이 커지는 순간 바닥이 어두워질 수 있다. [CampfireController](../../Assets/_Scripts/Campfire/CampfireController.cs)는 프레임마다 하나의 Flicker 값을 만들어 불꽃 머티리얼과 두 Light2D에 전달한다. 그림자의 움직임은 별도의 위치 보간으로 만든다.

[목차](../README.md) · [타이틀 씬](../../Assets/Scene/TitleScene.unity) · [머티리얼](../../Assets/Material/Title/M_Campfire.mat) · [Shader Graph](../../Assets/Graphic/Campfire.shadergraph)

## 느린 변화에 빠른 변화를 섞는 과정

아래는 UpdateFlicker의 앞부분이다. noiseTime은 Update에서 Time.deltaTime × flickerSpeed만큼 증가한다.

```csharp
float slowNoise = Mathf.PerlinNoise(noiseTime * 0.4f, 0f);
float fastNoise = Mathf.PerlinNoise(noiseTime * 1.5f, 10f);
float noise = slowNoise * 0.7f + fastNoise * 0.3f;
Flicker = Mathf.Clamp01((noise - 0.5f) * flickerStrength + 0.5f);
```

TitleScene에서 속도는 6, 전체 강도는 1이다. 기본 강도에 곱할 배율은 `1 + (2 × Flicker − 1) × 조명별 강도`다. 따라서 중앙값 0.5에서 두 조명은 각자의 초기 밝기로 돌아간다.

| Flicker 입력 예시 | 사물 조명 배율 | 바닥 조명 배율 |
|---|---:|---:|
| 0 | 0.435 | 0.576 |
| 0.5 | 1 | 1 |
| 1 | 1.565 | 1.424 |

씬에 기록된 계수 0.565와 0.424로 계산한 이론값이다. 두 조명의 변화 방향은 같고 바닥이 더 완만하다. 실제 노이즈가 매 주기 양 끝에 도달한다는 의미는 아니다.

## 그래프까지 값이 전달되는 경로

SpriteRenderer의 기존 MaterialPropertyBlock을 읽고 Shader.PropertyToID로 얻은 `_Flicker`에 값을 쓴다. 컨트롤러는 매 프레임 머티리얼을 새로 생성하지 않는다. 머티리얼에 저장된 0.6은 렌더러별 값이 설정되기 전의 에셋 값이다.

그래프의 프로퍼티 노드와 연결 정보를 추적한 결과다. 다른 입력 노드는 생략했다.

```mermaid
flowchart LR
    F[_Flicker] --> A[Add] --> M[Multiply] --> B[Add] --> S[Sample Texture 2D]
    S --> C[Base Color]
    S --> P[Posterize] --> T[Alpha]
```

Flicker가 최종 색상에 바로 곱해지는 구조로 설명하면 중간의 텍스처 샘플링과 알파 단계가 빠진다. 실제 화면에서 불꽃의 어느 영역이 얼마나 변하는지는 별도 캡처가 필요하다.

## 위치 흔들림과 수명

OnEnable에서 두 조명의 원래 위치와 강도를 저장한다. 반경 0.06 안의 목표 오프셋으로 0.2초 동안 InOutSine 보간하고, 완료 시 ChangeEndValue와 Restart로 트윈을 재사용한다. 두 조명에 같은 오프셋을 더해 상대 위치를 유지한다. OnDisable에서는 트윈이 있으면 Kill하고 원래 위치와 강도를 복구한다.

**면접 질문 — 밝기와 위치까지 같은 값으로 제어하는가?** 밝기와 셰이더는 같은 Flicker를 사용한다. 위치는 Random.insideUnitCircle로 따로 추첨한다. 따라서 일렁임 전체가 맵 시드로 재현되는 연출은 아니다.

## 검증 기록

`391aded`의 도입 기록과 `2b42e49`의 TitleScene, 머티리얼 GUID, 그래프 연결, 프로퍼티 이름을 정적으로 대조했다. 미커밋 ShaderScene은 기준에서 제외했다. 구현 완료, 부분 검증이다. 재활성화 시 위치 누적 여부와 Android 기기의 조명·투명 픽셀 처리 비용은 실측하지 않았다.
