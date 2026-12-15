using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RoomIconSet", menuName = "Data/RoomIconSet")]
public class RoomIconSet : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public RoomType Type;
        public Sprite Sprite;
    }

    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private List<Entry> entries = new();

    public Sprite GetSprite(RoomType type)
    {
        foreach (var entry in entries)
        {
            if (entry.Type == type && entry.Sprite != null)
            {
                return entry.Sprite;
            }
        }

        // 미배정 타입과 아이콘 누락은 공통 기본 이미지로 표시한다.
        return defaultSprite;
    }
}
