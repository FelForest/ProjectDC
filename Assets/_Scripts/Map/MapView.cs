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
    [Tooltip("인접한 방 중심 사이의 가로·세로 간격")]
    [SerializeField] private Vector2 roomSpacing = new Vector2(180f, 120f);
    [Tooltip("콘텐츠 가장자리에서 바깥쪽 방의 중심까지의 거리")]
    [SerializeField] private Vector2 padding = new Vector2(100f, 80f);
    [Tooltip("방과 연결선을 함께 이동합니다. 오른쪽과 위쪽이 양수입니다.")]
    [SerializeField] private Vector2 offset = Vector2.zero;
    [SerializeField] private Vector2 roomSize = new Vector2(100f, 100f);
    [SerializeField, Min(1f)] private float lineWidth = 3f;

    [Header("진행 경로 표시")]
    [SerializeField] private Color visitedLineColor = new Color(0.35f, 0.85f, 0.75f, 1f);
    [SerializeField] private Color availableLineColor = new Color(1f, 0.8f, 0.25f, 1f);
    [SerializeField] private Color lockedLineColor = new Color(0.6f, 0.6f, 0.6f, 0.35f);
    [SerializeField, Min(1f)] private float visitedLineWidth = 6f;

    private readonly Dictionary<int, RoomView> _roomViews = new();
    private readonly List<Image> _lines = new();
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
        if (content == null)
        {
            content = GetComponent<RectTransform>();
        }

        Clear();
        _map = map;
        _generatedRoot = CreateLayer("생성된 맵", content);
        RectTransform lines = CreateLayer("연결선", _generatedRoot);
        RectTransform rooms = CreateLayer("방", _generatedRoot);

        // 연결선을 먼저 만들어 방 아이콘 뒤에 표시한다.
        foreach (var edge in map.EnumerateConnections())
        {
            var line = CreateLine(edge.FromId, edge.ToId, lines);
            line.color = lockedLineColor;
            line.rectTransform.sizeDelta = new Vector2(0f, lineWidth);
            _lines.Add(line);
        }
        foreach (var info in map.Rooms)
        {
            RoomView view = Instantiate(roomPrefab, rooms);
            view.name = $"방_{info.Id}_{info.Type}";
            var rect = (RectTransform)view.transform;
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            view.Setup(info, roomIcons, info.Floor == 0
                ? RoomSelectionState.Available : RoomSelectionState.Locked);
            view.OnSelected += HandleRoomSelected;
            _roomViews.Add(info.Id, view);
            view.gameObject.SetActive(true);
        }
        ApplyLayout();
    }

#if UNITY_EDITOR
    private bool _layoutDirty;

    private void OnValidate()
    {
        roomSpacing = Vector2.Max(Vector2.one, roomSpacing);
        roomSize = Vector2.Max(Vector2.one, roomSize);
        padding = Vector2.Max(Vector2.zero, padding);
        _layoutDirty = true;
    }

    private void LateUpdate()
    {
        if (_layoutDirty && _map != null)
        {
            ApplyLayout();
            _layoutDirty = false;
        }
    }
#endif

    private void ApplyLayout()
    {
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            (_map.RoomCountPerFloor - 1) * roomSpacing.x + padding.x * 2f);
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
            _map.BossFloor * roomSpacing.y + padding.y * 2f);
        _generatedRoot.anchoredPosition = offset;

        foreach (var pair in _roomViews)
        {
            var rect = (RectTransform)pair.Value.transform;
            rect.sizeDelta = roomSize;
            rect.anchoredPosition = GetRoomPosition(pair.Key);
        }
        int index = 0;
        foreach (var edge in _map.EnumerateConnections())
        {
            UpdateLine(edge.FromId, edge.ToId, _lines[index]);
            index++;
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

    public void ShowProgress(int currentRoomId, IReadOnlyList<int> visitedRooms)
    {
        if (_map == null || !_roomViews.ContainsKey(currentRoomId))
        {
            throw new ArgumentOutOfRangeException(nameof(currentRoomId));
        }
        if (visitedRooms == null)
        {
            throw new ArgumentNullException(nameof(visitedRooms));
        }

        foreach (var view in _roomViews.Values)
        {
            view.SetSelectionState(RoomSelectionState.Locked);
        }
        foreach (int roomId in visitedRooms)
        {
            _roomViews[roomId].SetSelectionState(RoomSelectionState.Visited);
        }

        _roomViews[currentRoomId].SetSelectionState(RoomSelectionState.Selected);
        var nextRooms = _map.GetNextRoomIds(currentRoomId);

        for (int i = 0; i < nextRooms.Count; i++)
        {
            _roomViews[nextRooms[i]].SetSelectionState(RoomSelectionState.Available);
        }

        UpdatePathLines(currentRoomId, visitedRooms);
    }

    private void UpdatePathLines(int currentRoomId, IReadOnlyList<int> visitedRooms)
    {
        int index = 0;
        foreach (var edge in _map.EnumerateConnections())
        {
            var line = _lines[index];
            index++;
            Color color = lockedLineColor;
            float width = lineWidth;

            if (IsVisitedPath(edge.FromId, edge.ToId, visitedRooms))
            {
                color = visitedLineColor;
                width = visitedLineWidth;
            }
            else if (edge.FromId == currentRoomId)
            {
                color = availableLineColor;
            }

            line.color = color;
            var rect = line.rectTransform;
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, width);
        }
    }

    private static bool IsVisitedPath(int fromId, int toId, IReadOnlyList<int> visitedRooms)
    {
        for (int i = 1; i < visitedRooms.Count; i++)
        {
            if (visitedRooms[i - 1] == fromId && visitedRooms[i] == toId)
            {
                return true;
            }
        }

        return false;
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
        _lines.Clear();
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

        OnRoomSelected?.Invoke(roomId);
    }

    private Vector2 GetRoomPosition(int roomId)
    {
        float x = _map.GetRowOffset(roomId) * roomSpacing.x;
        float y = padding.y + roomId / 10 * roomSpacing.y;
        return new Vector2(x, y);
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

    private static Image CreateLine(int fromId, int toId, RectTransform parent)
    {
        var line = new GameObject($"연결_{fromId}_{toId}", typeof(RectTransform), typeof(Image));
        var image = line.GetComponent<Image>();
        image.raycastTarget = false;

        var rect = (RectTransform)line.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        return image;
    }

    private void UpdateLine(int fromId, int toId, Image image)
    {
        var rect = image.rectTransform;
        Vector2 from = GetRoomPosition(fromId);
        Vector2 to = GetRoomPosition(toId);
        Vector2 direction = to - from;
        rect.anchoredPosition = (from + to) * 0.5f;
        rect.sizeDelta = new Vector2(direction.magnitude, rect.sizeDelta.y);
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
