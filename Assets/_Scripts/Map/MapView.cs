using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class MapView : MonoBehaviour
{
    [Header("데이터와 프리팹")]
    [SerializeField] private MapManager mapManager;
    [SerializeField] private RectTransform content;
    [SerializeField] private RoomView roomPrefab;
    [SerializeField] private RoomIconSet roomIcons;

    [Header("배치")]
    [SerializeField] private Vector2 roomSpacing = new Vector2(140f, 90f);
    [SerializeField] private Vector2 padding = new Vector2(60f, 60f);
    [SerializeField, Min(1f)] private float lineWidth = 3f;
    [SerializeField] private Color lineColor = new Color(0.6f, 0.6f, 0.6f);

    private readonly Dictionary<int, RoomView> _roomViews = new();
    private RectTransform _generatedRoot;
    private MapLayout _map;

    public event Action<int> OnRoomSelected;

    private void OnEnable()
    {
        if (mapManager == null)
        {
            mapManager = FindFirstObjectByType<MapManager>();
        }
        if (mapManager != null)
        {
            mapManager.OnMapGenerated += Setup;
            if (mapManager.CurrentMap != null && !ReferenceEquals(_map, mapManager.CurrentMap))
            {
                Setup(mapManager.CurrentMap);
            }
        }
    }

    private void OnDisable()
    {
        if (mapManager != null)
        {
            mapManager.OnMapGenerated -= Setup;
        }
    }

    public void Setup(MapLayout map)
    {
        if (!MapManager.ValidateMap(map, out string error))
        {
            throw new ArgumentException($"표시할 맵이 유효하지 않습니다: {error}", nameof(map));
        }
        if (roomPrefab == null || roomIcons == null)
        {
            throw new InvalidOperationException("MapView에 RoomView 프리팹과 RoomIconSet을 연결해야 합니다.");
        }
        if (roomSpacing.x <= 0f || roomSpacing.y <= 0f || padding.x < 0f || padding.y < 0f)
        {
            throw new InvalidOperationException("방 간격은 양수, 여백은 0 이상이어야 합니다.");
        }
        if (content == null)
        {
            content = GetComponent<RectTransform>();
        }

        Clear();
        _map = map;
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            MapManager.FloorCount * roomSpacing.x + padding.x * 2f);
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
            (MapManager.RoomCountPerFloor - 1) * roomSpacing.y + padding.y * 2f);

        _generatedRoot = CreateLayer("생성된 맵", content);
        RectTransform lines = CreateLayer("연결선", _generatedRoot);
        RectTransform rooms = CreateLayer("방", _generatedRoot);

        // 연결선을 먼저 만들어 방 아이콘 뒤에 표시한다.
        foreach (var edge in map.Connections)
        {
            CreateLine(edge, lines);
        }
        foreach (var info in map.Rooms)
        {
            RoomView view = Instantiate(roomPrefab, rooms);
            view.name = $"방_{info.Id}_{info.Type}";
            var rect = (RectTransform)view.transform;
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = GetRoomPosition(info.Id);
            view.Setup(info, roomIcons, info.Floor == 0
                ? RoomSelectionState.Available : RoomSelectionState.Locked);
            view.OnSelected += HandleRoomSelected;
            _roomViews.Add(info.Id, view);
            view.gameObject.SetActive(true);
        }
    }

    public bool TryGetRoomView(int roomId, out RoomView view)
    {
        return _roomViews.TryGetValue(roomId, out view);
    }

    public void SetRoomSelectionState(int roomId, RoomSelectionState state)
    {
        if (!_roomViews.TryGetValue(roomId, out RoomView view))
        {
            throw new ArgumentOutOfRangeException(nameof(roomId), "표시 중인 방이 아닙니다.");
        }
        view.SetSelectionState(state);
    }

    // 현재 방을 클리어한 뒤 외부 진행 관리자가 호출한다. 클릭만으로 다음 방을 열지는 않는다.
    public void ShowNextRooms(int currentRoomId)
    {
        if (_map == null || !_roomViews.ContainsKey(currentRoomId))
        {
            throw new ArgumentOutOfRangeException(nameof(currentRoomId));
        }
        foreach (var pair in _roomViews)
        {
            pair.Value.SetSelectionState(pair.Key == currentRoomId
                ? RoomSelectionState.Selected : RoomSelectionState.Locked);
        }
        foreach (var edge in _map.Connections)
        {
            if (edge.FromId == currentRoomId)
            {
                _roomViews[edge.ToId].SetSelectionState(RoomSelectionState.Available);
            }
        }
    }

    public void Clear()
    {
        foreach (var view in _roomViews.Values)
        {
            if (view != null)
            {
                view.OnSelected -= HandleRoomSelected;
            }
        }
        _roomViews.Clear();
        _map = null;
        if (_generatedRoot != null)
        {
            // 재생 중 Destroy가 프레임 끝까지 지연되어도 이전 버튼은 즉시 비활성화한다.
            _generatedRoot.gameObject.SetActive(false);
            if (Application.isPlaying)
            {
                Destroy(_generatedRoot.gameObject);
            }
            else
            {
                DestroyImmediate(_generatedRoot.gameObject);
            }
            _generatedRoot = null;
        }
    }

    private void OnDestroy()
    {
        foreach (var view in _roomViews.Values)
        {
            if (view != null)
            {
                view.OnSelected -= HandleRoomSelected;
            }
        }
    }

    private void HandleRoomSelected(int roomId)
    {
        if (!_roomViews.TryGetValue(roomId, out RoomView view)
            || view.SelectionState != RoomSelectionState.Available)
        {
            return;
        }
        foreach (var pair in _roomViews)
        {
            pair.Value.SetSelectionState(pair.Key == roomId
                ? RoomSelectionState.Selected : RoomSelectionState.Locked);
        }
        // 실제 방 생성과 입장은 이 이벤트를 구독하는 RoomManager에서 연결한다.
        OnRoomSelected?.Invoke(roomId);
    }

    private Vector2 GetRoomPosition(int roomId)
    {
        return new Vector2(padding.x + roomId / 10 * roomSpacing.x,
            (roomId % 10 - MapManager.RoomCountPerFloor / 2) * roomSpacing.y);
    }

    private static RectTransform CreateLayer(string layerName, RectTransform parent)
    {
        var layer = new GameObject(layerName, typeof(RectTransform));
        var rect = (RectTransform)layer.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    private void CreateLine(MapConnection edge, RectTransform parent)
    {
        var line = new GameObject($"연결_{edge.FromId}_{edge.ToId}", typeof(RectTransform), typeof(Image));
        var image = line.GetComponent<Image>();
        image.color = lineColor;
        image.raycastTarget = false;

        var rect = (RectTransform)line.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        Vector2 from = GetRoomPosition(edge.FromId);
        Vector2 to = GetRoomPosition(edge.ToId);
        Vector2 direction = to - from;
        rect.anchoredPosition = (from + to) * 0.5f;
        rect.sizeDelta = new Vector2(direction.magnitude, Mathf.Max(1f, lineWidth));
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    [ContextMenu("현재 맵 표시")]
    private void ShowCurrentMap()
    {
        if (mapManager == null)
        {
            mapManager = FindFirstObjectByType<MapManager>();
        }
        if (mapManager == null || mapManager.CurrentMap == null)
        {
            Debug.LogWarning("MapManager에서 먼저 맵을 생성해야 합니다.", this);
            return;
        }
        Setup(mapManager.CurrentMap);
    }
}
