using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// DevScene 전용. 실제 방에 입장하지 않고 경로를 끝까지 확인한다.
public sealed class DevMapScreen : MonoBehaviour
{
    [SerializeField] private MapManager mapManager;
    [SerializeField] private MapView mapView;
    [SerializeField] private ScrollRect scroll;
    [SerializeField] private Button newMapButton;
    [SerializeField] private Text seedLabel;

    private readonly List<int> visitedRooms = new();
    private readonly System.Random _random = new System.Random();

    private void OnEnable()
    {
        newMapButton.onClick.AddListener(GenerateMap);
        mapManager.OnMapGenerated += ShowSeed;
        mapView.OnRoomSelected += HandleRoomSelected;
    }

    private void Start()
    {
        GenerateMap();
    }

    private void OnDisable()
    {
        newMapButton.onClick.RemoveListener(GenerateMap);
        mapManager.OnMapGenerated -= ShowSeed;
        mapView.OnRoomSelected -= HandleRoomSelected;
    }

    private void HandleRoomSelected(int roomId)
    {
        visitedRooms.Add(roomId);
        mapView.ShowProgress(roomId, visitedRooms);
    }

    private void GenerateMap()
    {
        visitedRooms.Clear();
        mapManager.GenerateMap(_random.Next(), Difficulty.Normal);
        Canvas.ForceUpdateCanvases();
        scroll.StopMovement();
        scroll.verticalNormalizedPosition = 0f;
    }

    private void ShowSeed(MapLayout map)
    {
        seedLabel.text = $"SEED   {map.Seed}";
    }
}
