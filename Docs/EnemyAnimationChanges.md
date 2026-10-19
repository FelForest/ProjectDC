# 적 애니메이션 분리 (2026-10-15)

## 변경
- Character/Enemy/Animation/EnemyAnimationController.cs: Animator 참조와 공격 트리거·상태 대기, 이동 Bool, 사망 상태 재생을 관리.
- AttackAction: 공격 효과 구성과 애니메이션 이벤트의 피해 적용 담당. PlayAttack 호출로 연출 위임. 취소·사망·공격 종료 후 이벤트 무시.
- MoveAction: 실제 이동 담당. SetMoving 호출로 연출 위임. 취소 시 finally에서 이동 표시 해제.
- Enemy: 애니메이션 컴포넌트 확보, 사망 상태 및 개체별 취소 토큰 추가. 사망 시 진행 행동 취소, Collider2D 비활성화, 사망 재생, 매니저 보고. 완료 이벤트에서 오브젝트 삭제.
- MeleeEnemy.prefab: 새 컴포넌트 추가 및 기존 Animator 연결. Action의 이전 애니메이션 필드 제거.
- Assembly-CSharp.csproj: 새 스크립트 컴파일 항목 동기화.

## Unity에서 사망 클립 연결
현재 MonsterA.controller에는 Death 상태와 사망 클립이 없다. 코드에서 클립 자체를 생성하지 않았으며, 연결 전에는 사망한 적이 충돌 없이 화면에 남고 경고가 출력된다.
1. 사망 클립을 제작하고 Loop Time을 끈다.
2. Animator의 기본 레이어에 Death 상태를 만들고 해당 클립을 연결한다. 코드에서 직접 Play하므로 진입 전이와 트리거는 필수가 아니다.
3. Death 상태가 재생 완료 전 다른 상태로 전환되지 않도록 설정한다.
4. 클립 마지막에 CompleteDeath 애니메이션 이벤트를 추가한다. Animator와 EnemyAnimationController는 현재 같은 오브젝트에 있다.
5. 기존 공격 클립의 Attack 이벤트는 유지한다. 피해 처리용이며 AttackAction이 수신한다.

## 검증
- dotnet build 성공: 오류 0개, 경고 20개.
- Action에서 직접 Animator를 제어하는 코드 제거 확인.
- Unity Play Mode와 사망 클립 재생은 미검증.

확인할 동작: 이동·공격 유지, 이동 취소 시 Walk 해제, 공격 중 사망 시 피해 중단, 사망 후 충돌 차단, CompleteDeath 호출 시 제거.
마지막 적의 사망 즉시 기존 승리 이벤트와 보상 처리가 시작된다. 사망 연출 종료까지 보상을 지연하는 정책은 이번 변경에 포함하지 않는다.
