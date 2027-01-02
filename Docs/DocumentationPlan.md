# DeadCylinder 기술 문서 작성 계획

## 전체 진행 현황

- [x] Phase 0 현황 분석과 목차 구성
- [x] Phase 1 공통 아키텍처
- [x] Phase 2 UI 및 입력
- [x] Phase 3 설정 및 저장
- [x] Phase 4 전투
- [x] Phase 5 적
- [x] Phase 6 캐릭터와 효과
- [x] Phase 7 총알과 실린더
- [x] Phase 8 모듈과 워크벤치
- [x] Phase 9 맵과 방
- [x] Phase 10 렌더링과 연출
- [x] Phase 11 성능과 문제 해결
- [x] Phase 12 AI 활용
- [x] Phase 13 최종 검수

## 현재 작업

- Phase 0~13 문서 작성과 정적 검수 완료. 각 체크는 문서화 범위다. 플레이 검증과 제출자 본인의 기여도 확인은 별도다. [대표 사례 요약](Development/PortfolioHighlights.md)에 맵 성능, 발사체 대기, 적 풀링을 선별했다.

- 기준 커밋 `2b42e49`. [작성 지침](DocumentationGuide.md)과 [기획 문서](DeadCylinder_Design.md)를 기준으로 조사했다.
- Phase 0에서 기존 문서 11개와 스크립트 폴더 26개를 분류하고 주요 호출과 에셋 참조를 표본 조사했다.
- 승인 범위는 계획·목차 생성, 상세 기술 문서 연속 작성과 검증, 이후 제출 사례 선별이다. 개발자가 후속 문서의 승인 판단을 위임했다. 기존 문서 이동·삭제는 보류한다. 게임 파일 변경, 신규 측정, 커밋과 푸시는 포함하지 않는다.
- 시작 시 스테이징된 변경 없음. UIManager.cs의 팝업 주소 HashSet은 미커밋이다. ShaderScene.unity와 ProjectSettings.asset도 수정 표시가 있었다. DocumentationGuide.md, PopupStack.md, Saloon/preview.png 및 메타 파일은 미추적이었다.

## 실행 순서

각 행에서 화살표로 나눈 흐름을 독립적으로 검토한다. 공통 기반 이후 기존 측정 자료가 있는 맵 생성 사례를 앞당긴다. 방 진행은 전투와 저장 경로를 확인한 뒤 다룬다.

| 단계 | 우선순위 | 선행 | 조사 파일과 분할 기준 | 규모와 이유 |
|---|---|---|---|---|
| 1 | 높음 | 0 | GameManager, Singleton, BootstrapScene → SceneController 계열 | 보통 · 공통 수명과 씬 수명 |
| 2 | 높음 | 1 | UIManager, UIBase → PopupUI, Addressables → InputManager, 일시정지 | 큼 · 핸들 소유권과 입력 복구 |
| 3 | 높음 | 1, 2 | SettingManager, 설정 ViewModel → SaveManager, RunSaveData | 큼 · 설정 적용과 런 복원 경로가 다름 |
| 9-A | 최우선 | 3 | MapManager, MapData → RoomAssigner | 큼 · 시드, 교차 방지, 연결 검증 |
| 11-A | 최우선 | 9-A | Profiling/MapGeneration/2026-12-18의 README, CSV, 재현 코드 | 보통 · 세 버전의 측정 조건 대조 |
| 4 | 최우선 | 1, 3 | BattleRoomView → BattleManager → TurnManager | 큼 · 승패, 취소, 종료 경합 |
| 5 | 최우선 | 4 | WaveData, EnemyData → EnemyCreator → Selector, Action → 사망과 반환 | 큼 · 에셋과 풀 수명 및 연출 연동 |
| 6 | 높음 | 4, 5 | Character, Stat → Effect, Receiver → Buff, Element | 큼 · 상태 소유권과 턴 경계 |
| 7 | 최우선 | 4, 6 | BulletDeck → Chamber, CartridgeBelt → 발사체 | 큼 · 소유권과 충돌 완료 조건 |
| 8 | 최우선 | 7 | Module, Inventory → 워크벤치 입력과 화면 갱신 | 큼 · 장착 데이터와 UI 동기화 |
| 9-B | 최우선 | 9-A, 3, 4 | MapView, Room → 전투, 보상, 저장 | 큼 · 방 이동과 복원 연계 |
| 10 | 보통 | 1 | Campfire와 Shader Graph → 조명, 카메라, 사운드 | 보통 · 연출별 분리 가능 |
| 11-B | 최우선 | 2, 5, 7 | UIManager, PoolManager, 발사체와 Git 비교 | 큼 · 복잡도와 실측 근거 구별 |
| 12 | 보통 | 사례 확보 | AGENTS.md, 작업 기록 → 기여도와 검증 한계 | 보통 · 개발자 판단 확인 필요 |
| 13 | 필수 | 전체 | 목차, 본문, 원본 대조 → 대표 사례와 면접 질문 | 보통 · 링크와 근거 재검수 |

## 문서별 기록

| 문서 | 상태 | 주요 근거 | 검토 기준 | 추가 확인 |
|---|---|---|---|---|
| [목차](README.md) | 작성 | Docs 목록 | 기존 자료와 예정 주제 구분 | 새 페이지마다 링크 갱신 |
| [초기화](Architecture/GameInitialization.md) | 작성 · 부분 검증 | GameManager, BootstrapScene, TitleUI | 저장 판정과 활성화 | 저장 상태별 실행 |
| [씬 전환](Architecture/SceneTransition.md) | 작성 · 부분 검증 | SceneController 계열, 세 씬 | 루트 배치와 취소 처리 | 중복 입력 및 복원 |
| [UI 생성과 해제](UI/UIManagement.md) | 작성 · 부분 검증 | UIManager, UI 그룹, 프리팹 | 정적 대조 | 취소와 해제 횟수 |
| [입력과 일시정지](UI/InputAndPause.md) | 작성 · 부분 검증 | InputManager, PausePopup | 정적 대조 | Android 및 전투 정지 |
| [설정창 MVVM](UI/SettingsMVVM.md) | 작성 · 부분 검증 | SettingPopup, 일반·오디오 탭 | 정적 대조 | 탭 왕복과 재구독 |
| [설정 저장](Data/SettingsPersistence.md) | 작성 · 부분 검증 | SettingsData, SoundManager | 정적 대조 | BGM과 일반 옵션 소비 |
| [모험 저장과 복원](Data/SaveAndResume.md) | 작성 · 부분 검증 | RunDataFactory, GameSceneController | 정적 대조 | 모듈만 있는 보상 복원 |
| [시드 맵 생성](Gameplay/MapGeneration.md) | 작성 · 부분 검증 | MapManager, RoomAssigner | 정적 대조 | 경계값 재실행 |
| [맵 생성 최적화](Development/MapGenerationOptimization.md) | 작성 · 부분 검증 | 기존 CSV 30,000행 | 평균과 P95 재계산 | 최신 빌드 및 실기기 |
| [전투방과 승패](Combat/BattleLifecycle.md) | 작성 · 부분 검증 | 승패 | 정적 대조 | 보상 연결 |
| [턴과 발사 완료](Combat/TurnSystem.md) | 작성 · 부분 검증 | TurnManager·PlayerBulletController | 정적 대조 | 연타와 전멸 |
| [웨이브 구성](Combat/EnemyWave.md) | 작성 · 부분 검증 | WaveGenerator·WaveData | 정적 대조 | 다중 그룹 |
| [적 풀링](Combat/EnemyPooling.md) | 작성 · 부분 검증 | EnemyCreator·PoolManager | 정적 대조 | 재대여 |
| [근접 행동](Combat/EnemyAction.md) | 작성 · 부분 검증 | MeleeSelector·MonsterA | 정적 대조 | 타격 시점 |
| [캐릭터와 스탯](Combat/CharacterAndStat.md) | 작성 · 부분 검증 | StatContainer·HealthStat | 정적 대조 | 체력 독립성 |
| [효과와 화염](Combat/EffectAndBuff.md) | 작성 · 부분 검증 | BuffController·Flame | 정적 대조 | 아이콘 연결 |
| [총알과 덱](Gameplay/BulletAndDeck.md) | 작성 · 부분 검증 | BattlePile·CartridgeBelt | 정적 대조 | 부족 시 리필 |
| [실린더와 발사체](Gameplay/CylinderAndProjectile.md) | 작성 · 부분 검증 | Cylinder·BulletCollision | 정적 대조 | 관통과 회수 |
| [모듈과 워크벤치](Gameplay/ModuleAndWorkbench.md) | 작성 · 정적 검토 | Bullet, ModifiableManager | 구현과 근거 구분 | 진입과 편집 후 저장 |
| [방 선택과 선행 생성](Gameplay/RoomProgression.md) | 작성 · 정적 검토 | MapManager, RoomManager | 구현과 근거 구분 | 빠른 선택과 중도 퇴장 |
| [모닥불과 2D 조명](Rendering/CampfireShader.md) | 작성 · 정적 검토 | TitleScene, Campfire.shadergraph | 구현과 근거 구분 | 모바일 비용 |
| [카메라와 효과음](Rendering/GamePresentation.md) | 작성 · 정적 검토 | UIManager, SoundManager | 구현과 근거 구분 | 효과음 연결 |
| [자료구조와 성능 검토](Development/Performance.md) | 작성 · 정적 검토 | UIManager 차이, 풀과 턴 | 구현과 근거 구분 | 별도 실측 |
| [AI 활용과 검증](Development/AIWorkflow.md) | 작성 · 정적 검토 | 지침, 씬 참조, 문서 이력 | 구현과 근거 구분 | 직접 기여 범위 |
| [포트폴리오 핵심 사례](Development/PortfolioHighlights.md) | 작성 · 정적 검토 | 맵, 턴, 적 풀링 | 제출 후보 선별 | 제출 영상과 본인 검토 |
| [팝업](PopupStack.md) | 기존 문서 대조 완료 | UIManager.cs 작업 사본 | 주소 집합과 스택 일관성 | 취소 시 핸들 반환 |

## 설계 결정과 질문

- 기획서의 이식 미확인 기록 이후 실제 WaveData.asset에서 MeleeEnemyData.asset 두 개체를 지정한다. 해당 SO는 Melee.asset과 MeleeEnemy.prefab을 참조한다. 생성 담당은 EnemyCreator다. 프리팹 재사용 시 상태 초기화와 사망 연출 후 반환은 추가 검증한다.
- 기획서의 경로 폐기안과 달리 MapManager는 CrossesExisting으로 다음 후보를 검사한다. V0~V2 결과는 Windows Editor 측정이다. 현재 코드와 재현 버전을 대조하기 전에는 실기기 성과로 인용하지 않는다.
- 기획서에서 보류한 저장은 5f19517에 스냅샷 구현 기록이 있다. 중복 보상 방지와 저장 실패는 별도 확인한다.
- 전투 종료 변경은 전투 생명주기, 적 애니메이션 변경은 적 행동, 버프 변경은 상태 효과 문서에서 다룬다. 기존 변경 기록은 보존한다. 맵 UI 설정은 생성 알고리즘과 구분한다.
- 팝업 설명은 PopupStack을 기준으로 한다. 디자인 패턴은 시스템별 참여 객체에 연결한다. 기획 메모와 Study 자료는 구현 증거로 사용하지 않는다.
- 개발자에게 확인할 내용은 당시 검토한 대안, 실제 장애 재현 조건, 직접 기여 범위와 기기 검증 이력이다. 자료로 해소되지 않는 항목만 해당 단계에서 질문한다.

- 추가 검증 후보는 BGM 및 일반 옵션의 실제 소비와 모듈 보상 단독 저장의 복원 조건이다. 현재 전투의 총알 보상과 구분한다.

- Phase 4~7에서 기존 전투 자료를 이력으로 보존하고 현재 구현을 별도 작성했다. GameScene의 보상 참조 미연결을 확인하여 저장 문서도 정정했다. MeleeEnemy 버프 UI 참조도 비어 있다. 독립 원소·면역은 현재 화염 처리에서 확인되지 않았다. 이동 한도를 정확히 소진할 때 행동권을 소비하는 규칙은 의도 확인 대상이다.

- Phase 8~13에서 Workbench 비활성 및 전용 방 미등록, 효과음 프리팹 미연결을 확인했다. 타이틀 셰이더는 그래프 연결까지 검토했다. 기존 Study 문서의 PC 종속 링크 5개는 프로젝트 상대 경로와 패키지 잠금 버전으로 교체했다. DesignPatterns의 발사 주체와 행 링크를 정정하고 이전 Character.Awake 구조를 변경 이력으로 구분했다.

## 다음 작업

문서화 단계는 마쳤다. 이후에는 보상과 워크벤치의 실제 진입 가능 여부, 전투 취소, 재대여 상태를 실행 검증하고 제출용 영상과 직접 기여 근거를 보강한다. 이번 작업에서는 Unity 실행·컴파일, 신규 측정, 게임 수정, 커밋을 하지 않았다. 새 세션에서는 [인수인계 양식](DocumentationGuide.md#세션-인수인계)에 따라 HEAD, 작업 사본, 승인 범위와 마지막 검증 결과를 대조하고 변경된 근거부터 다시 읽는다.
