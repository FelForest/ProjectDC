# 맵 UI 설정과 사용

## DevScene에서 미리보기

Play를 누르면 DevMapScreen이 Normal 난이도의 맵을 자동 생성한다. 좌측 상단에서 시드를 확인하고 우측의 '새 맵 생성'으로 다시 뽑는다. 시작방을 누르면 다음 선택지가 열린다. 이 동작은 개발용이며 전투나 보상을 실행하지 않는다.

MapBackground는 화면에 고정한다. 투명한 MapViewport가 빈 공간에서도 가로 드래그를 받는다. 스크롤 영역의 위치와 크기는 MapViewport의 RectTransform으로, 방과 연결선의 상대 위치는 MapView의 Offset으로 조정한다. 새 맵 생성 시 스크롤은 시작점으로 돌아간다.

## 구성
- MapManager: RoomInfo 목록과 연결 데이터를 생성한다.
- MapView: 데이터로 RoomView와 연결선 Image를 생성하고 좌표를 배치한다.
- RoomView: 방 타입 아이콘, Locked/Available/Selected 상태, 방 ID 클릭 이벤트를 제공한다.
- RoomIconSet: 방 타입과 Sprite의 공통 매핑 에셋이다.

## Unity 설정
1. Project 창의 Create > Data > RoomIconSet에서 설정 에셋을 만든다.
2. Default Sprite에 미배정 방용 아이콘을 넣고 Entries에 타입별 이미지를 등록한다. 미등록 타입은 기본 아이콘을 사용한다.
3. Canvas 아래 UI Image를 만들고 크기를 지정한다. 같은 오브젝트에 RoomView를 추가하면 Button이 함께 추가된다. Icon에 해당 Image를 연결하고 프리팹으로 만든다. Selected Indicator는 선택 사항이며 루트가 아닌 장식용 자식 오브젝트를 지정한다.
4. Canvas 아래 맵용 UI 오브젝트를 만들고 MapView를 추가한다. Map Manager, Room Prefab, Room Icons를 연결한다.
5. Content에 방과 선을 담을 RectTransform을 연결한다. 긴 가로 맵에는 가로 ScrollRect의 Content를 사용하는 것을 권장한다. 이 Content에는 LayoutGroup이나 ContentSizeFitter를 사용하지 않는다. MapView가 크기를 지정한다.
6. Canvas의 GraphicRaycaster와 씬의 EventSystem이 있어야 클릭할 수 있다.
7. Play 모드에서 MapManager의 컴포넌트 메뉴 '시드로 맵 생성'을 실행한다. MapView가 OnMapGenerated 이벤트를 받아 표시한다. 이미 생성된 맵은 MapView의 메뉴 '현재 맵 표시'로도 표시할 수 있다.

MapView가 켜질 때 같은 맵이 이미 표시 중이라면 선택 상태를 유지한다. 비활성화 중 새 맵이 생성되었다면 다시 켜질 때 갱신한다.

## 선택 흐름
초기에는 첫 층만 Available, 나머지는 Locked이다. Available인 방을 누르면 해당 방을 Selected, 나머지를 Locked로 바꾸고 MapView.OnRoomSelected(int roomId)를 호출한다.

실제 방 입장 연동은 보류 중이다. 인게임에서는 방 완료 조건을 충족한 뒤 MapView.ShowNextRooms(roomId)를 호출한다. 연결된 다음 방만 Available이 된다. UI를 닫았다 켜는 것만으로 방이 완료되지는 않는다.

외부에서 SetRoomSelectionState(roomId, state)를 사용해 개별 표시 상태를 바꿀 수 있다. 이 API와 ShowNextRooms는 표현 계층이므로 방 완료·이동 규칙 자체는 RoomManager에서 판단해야 한다.

RoomView.SelectionState는 맵 선택 상태이며 RoomInfo.InitialStatus와는 별개다. 시작방과 보스방 사이의 일반 방 타입은 현재 Unassigned이며 기본 아이콘이 표시된다.

## 확인할 동작
- 컴파일 검증: 오류 0개, 기존 경고 20개.
- 로직 검증: Unity API 대체 객체를 사용하는 별도 .NET 검사에서 아이콘 매칭·기본 이미지, 재초기화, 선택 상태별 클릭 제한, 방 ID 이벤트, 활성화 전환 시 구독 중복 방지를 확인했다. 실제 Unity 렌더링과 Canvas 클릭 입력은 검증하지 않았다.

Unity에서 다음을 확인한다.

- 방 수와 연결선 수가 CurrentMap의 데이터와 일치하는가.
- 같은 Content로 다시 Setup해도 이전 맵 버튼과 선이 중복되지 않는가.
- Locked/Selected는 클릭되지 않고 Available만 선택되는가.
- 선택 시 OnRoomSelected가 한 번 전달되는가.
- ShowNextRooms 호출 전에는 다음 방이 열리지 않는가.
- UI를 껐다 켰을 때 선택 상태가 유지되는가.
- 타입별 Sprite와 기본 Sprite가 올바르게 표시되는가.

에디터 메뉴를 통해 생성한 View는 씬 GameObject다. CurrentMap과 UI의 선택 상태는 저장 기능이 아니므로 스크립트 재컴파일·플레이 종료 후 유지가 보장되지 않는다. 실제 사용은 Play 모드에서 확인한다.
