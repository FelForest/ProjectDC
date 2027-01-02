# DeadCylinder 기술 문서

DeadCylinder는 모듈을 장착한 총알을 실린더에 장전해 싸우고 분기형 던전을 진행하는 Unity 2D 싱글 플레이 턴제 로그라이크다. 이 목차는 구현 근거와 설계 결정, 검증 자료를 찾아보기 위한 출발점이다.

**먼저 읽기** · [포트폴리오 핵심 사례](Development/PortfolioHighlights.md) — 맵 성능 비교, 발사체 완료 대기, 적 재사용을 한 페이지에서 확인할 수 있다.

## 핵심 기술 사례

| 사례 | 살펴볼 질문 | 현재 자료 |
|---|---|---|
| 맵 생성 최적화 | 교차 검사 범위를 줄이면 순회 횟수와 할당량은 어떻게 달라지는가? | [맵 생성 최적화](Development/MapGenerationOptimization.md) |
| 전투 종료 | 승패가 결정되면 진행 중인 턴을 어떻게 끝내는가? | [전투방과 승패](Combat/BattleLifecycle.md) · [종료 변경 기록](BattleEndChanges.md) |
| 적 생성과 행동 | 프리팹 재사용과 타격 시점은 누가 관리하는가? | [적 풀링](Combat/EnemyPooling.md) · [근접 행동](Combat/EnemyAction.md) |
| 팝업 | 뒤로가기 시 어느 화면과 리소스를 해제하는가? | [팝업 스택](PopupStack.md) · 미커밋 변경 포함 |
| 설정 화면 | 적용 전 편집 상태를 누가 소유하는가? | [설정창 MVVM](UI/SettingsMVVM.md) |
| 저장과 이어하기 | 전투와 보상 중 어디에서 복원하는가? | [모험 저장과 복원](Data/SaveAndResume.md) |

## 시스템별 문서

- **Architecture** — [게임 초기화](Architecture/GameInitialization.md) · [씬 전환과 진입](Architecture/SceneTransition.md) (정적 부분 검증)
- **UI** — [팝업 스택](PopupStack.md), [UI 생성과 해제](UI/UIManagement.md) · [입력과 일시정지](UI/InputAndPause.md) · [설정창 MVVM](UI/SettingsMVVM.md)
- **Data** — [설정 저장](Data/SettingsPersistence.md) · [모험 저장과 복원](Data/SaveAndResume.md)
- **Combat** — [전투방과 승패](Combat/BattleLifecycle.md) · [턴과 발사 완료](Combat/TurnSystem.md) · [웨이브 구성](Combat/EnemyWave.md) · [적 풀링](Combat/EnemyPooling.md) · [근접 행동](Combat/EnemyAction.md) · [캐릭터와 스탯](Combat/CharacterAndStat.md) · [효과와 화염](Combat/EffectAndBuff.md)
- **Gameplay** — [맵 UI 설정](MapViewSetup.md) · [시드 맵 생성](Gameplay/MapGeneration.md). [총알과 덱](Gameplay/BulletAndDeck.md) · [실린더와 발사체](Gameplay/CylinderAndProjectile.md). [모듈과 워크벤치](Gameplay/ModuleAndWorkbench.md) · [방 선택과 선행 생성](Gameplay/RoomProgression.md)
- **Rendering** — [모닥불과 2D 조명](Rendering/CampfireShader.md) · [카메라와 효과음](Rendering/GamePresentation.md)
- **Development** — [맵 생성 최적화](Development/MapGenerationOptimization.md). [자료구조와 성능 검토](Development/Performance.md) · [AI 활용과 검증](Development/AIWorkflow.md) · [포트폴리오 핵심 사례](Development/PortfolioHighlights.md)

## 기존 전투 자료

[이전 전투방 구성](BattleRoomLifecycle.md) · [버프 변경](BuffChanges.md) · [적 애니메이션 변경](EnemyAnimationChanges.md)

## 기획 및 학습 자료

- [게임 기획 및 인수인계](DeadCylinder_Design.md) · [타이틀과 선술집 기획](TitleAndTavernConcept.md)
- [디자인 패턴 정리](DesignPatterns.md) · [Coroutine과 UniTask](Study/Async_Coroutine_UniTask.md)

## 문서 상태

기존 변경 기록은 작성 당시의 자료다. 단계 완료 표시는 문서 작성 기준이다. 현재 씬에서 워크벤치 진입과 보상·효과음 연결은 추가 확인이 필요하다. 시스템별로 구현 상태(기획·설계·구현 중·구현 완료·보류)와 검증 상태(미검증·부분 검증·검증 완료)를 따로 기록한다.

[작성 지침](DocumentationGuide.md) · [진행 계획과 인수인계](DocumentationPlan.md)
