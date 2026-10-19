# 버프 구조 변경 (2026-10-15)

- 사용하지 않는 BurnBuff.cs와 해당 .meta 삭제.
- BuffData에 Timing(행동 전/후), StackDecreasePerExecution(실행 후 감소량) 추가. 같은 데이터의 재적용은 스택을 더하는 방식 유지.
- BuffBase는 데이터와 현재 스택을 보관하고 데이터의 Effect 목록을 실행. 취소된 토큰, 소진된 스택, 비어 있는 효과 목록을 처리.
- BuffController는 클래스 타입 대신 BuffData로 중첩 여부를 판단. 실행 중 목록 변경에 대비해 복사본을 순회하고 소진된 버프는 즉시 제거. 공유 제거 대기 목록 삭제.
- BuffUIController도 BuffData로 아이콘 구분. 이름이 같은 별개 데이터는 서로 다른 아이콘으로 관리.
- Enemy의 버프 UI 연결이 없어도 이벤트 구독 시 오류가 나지 않도록 처리.
- Burn 효과는 데이터가 없거나 스택이 0 이하이면 적용하지 않음.
- Flame.asset은 Timing=Before, StackDecreasePerExecution=1로 명시. 기존 3스택 화상은 3, 2, 1 피해 후 제거.
- Unity 자동 생성 Assembly-CSharp.csproj에서 삭제된 BurnBuff의 컴파일 항목 제거.

## 검증
dotnet build 성공: 오류 0개, 경고 20개. Unity Play Mode는 미실행.

## 수동 확인
1. 화상 3스택 적용 후 적 행동 전에 피해가 3, 2, 1 순서로 발생하고 아이콘이 제거되는지 확인.
2. 동일 화상 재적용 시 스택이 합쳐지는지 확인.
3. 다른 BuffData는 이름이 같아도 효과와 UI가 별개인지 확인.
4. Timing=After로 설정한 데이터는 적 행동 후에 실행되는지 확인.
5. 감소량 0은 스택을 유지하고, 2는 매 실행마다 2씩 감소하는지 확인.
6. 전투 종료 후 추가 버프 효과가 실행되지 않는지 확인.

스택 기반 효과는 Effect.Execute(IEffectReceiver, int)를 구현해야 함. 감소량 0인 버프의 별도 해제 기능, 보호막·기절 등 반응형 효과는 이번 범위에 포함하지 않음.
