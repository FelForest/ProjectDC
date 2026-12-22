using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class CampRoomView : RoomObject
{
    [Header("Camp UI")]
    [SerializeField] private GameObject campRoot;
    [SerializeField] private Button completeButton;

    protected override void OnBound(RoomBase room)
    {
        if (room is not CampRoom campRoom)
        {
            throw new ArgumentException(
                "CampRoom만 연결할 수 있습니다.", nameof(room));
        }

        if (campRoot == null || completeButton == null)
        {
            throw new InvalidOperationException(
                "CampRoot 또는 CompleteButton이 연결되지 않았습니다.");
        }

        campRoom.OnCampRequested += Open;
        completeButton.onClick.AddListener(HandleComplete);
    }

    protected override void OnUnbound(RoomBase room)
    {
        if (room is CampRoom campRoom)
        {
            campRoom.OnCampRequested -= Open;
        }

        if (completeButton != null)
        {
            completeButton.onClick.RemoveListener(HandleComplete);
        }

        Close();
    }

    private void Open()
    {
        campRoot.SetActive(true);
    }

    private void Close()
    {
        if (campRoot != null)
        {
            campRoot.SetActive(false);
        }
    }

    private void HandleComplete()
    {
        if (Room is CampRoom campRoom)
        {
            campRoom.FinishCamp();
        }
    }
}
