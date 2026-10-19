# 전투 종료 처리 변경 (2026-10-15)

## 적용 범위
전투 승리·패배 감지, 중복 종료 방지, 진행 중인 턴 취소, 승리 보상 연결.

## 수정 파일
- `Assets/_Scripts/System/BattleSystem.cs`: 플레이어 사망을 패배로 처리. IsBattleOver와 OnVictory/OnDefeat 추가. 종료 이벤트는 전투당 한 번 발생하며 BeginBattle로 상태 초기화. 활성화/비활성화 시 이벤트 구독과 해제.
- `Assets/_Scripts/System/TurnSystem.cs`: OnBattleEnd를 StopTurnLoop에 연결. 정상적인 종료 취소 예외 처리, 비활성화·파괴 시 취소 및 자원 해제, 초기 턴 UI 갱신.
- `Assets/_Scripts/Cylinder/Cylinder.cs`: 발사·비우기 대기에 취소 토큰 전달. 발사 직전 취소 확인, 취소되어도 발사 잠금 해제.
- `Assets/_Scripts/Character/Enemy/EnemyAction/AttackAction.cs`: 취소된 행동의 애니메이션 이벤트에서 피해를 적용하지 않음.
- `Assets/_Scripts/Bullet/BulletObject/ShootingBullet/ShootingBulletObject.cs`: 종료 후 남아 있는 발사체의 효과 적용 방지.
- `Assets/_Scripts/System/RewardSystem.cs`: 승리 이벤트에서 기존 모듈 보상 표시. 중복 호출 분기 제거 및 Skip 표기 수정. 보상 시스템이 활성화되어 있고 기존 UI 참조와 RewardManager가 설정되어 있어야 함.

## 검증 결과
`dotnet build Assembly-CSharp.csproj --no-restore --verbosity quiet` 성공: 오류 0개, 경고 20개. 경고에는 어셈블리 버전 충돌, 기존 중복 using, 멤버 숨김 및 미사용 이벤트가 포함됨.
Unity Play Mode 실행 검증은 수행하지 않음.

## Unity에서 확인할 항목
1. 마지막 적 처치 시 추가 발사·적 행동·턴 수 증가·탄띠 보충이 중단되는지 확인.
2. 플레이어 사망 시 진행 중인 적 행동이 취소되고 턴 종료 요청이 무시되는지 확인.
3. 종료 후 남은 발사체와 공격 애니메이션 이벤트가 피해를 추가하지 않는지 확인.
4. 승리 보상이 한 번 표시되고 패배 시에는 표시되지 않는지 확인.

## 후속 작업
입력 전체 잠금, 패배 화면, 다음 전투의 적 재생성·체력 복원·슬롯 정리 및 보상 정책은 별도 구현 필요. BeginBattle는 종료 상태만 초기화하며 다음 전투 전체를 구성하지 않음. 진행 중인 전투를 다시 시작하는 기능은 이번 범위에 포함하지 않음.
