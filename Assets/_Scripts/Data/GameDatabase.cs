using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameDatabase", menuName = "Database/GameDatabase")]
public sealed class GameDatabase : ScriptableObject
{
    [SerializeField] private GameData[] gameData = Array.Empty<GameData>();

    private Dictionary<uint, GameData> dataDictionary;

    public void Setup()
    {
        var dictionary = new Dictionary<uint, GameData>(gameData.Length);

        foreach (GameData data in gameData)
        {
            if (data == null)
            {
                throw new InvalidOperationException(
                    "GameDatabase에 비어 있는 데이터가 있습니다.");
            }

            if (data.Id == GameData.NoneId)
            {
                throw new InvalidOperationException(
                    $"{data.name}의 ID가 할당되지 않았습니다.");
            }

            if (!dictionary.TryAdd(data.Id, data))
            {
                throw new InvalidOperationException(
                    $"ID {data.Id} 중복. {dictionary[data.Id].name}, {data.name}");
            }
        }

        dataDictionary = dictionary;
    }

    public T GetRequiredData<T>(uint id) where T : GameData
    {
        T data = GetData<T>(id);

        if (data == null)
        {
            throw new InvalidOperationException(
                $"{typeof(T).Name} 데이터를 복원할 수 없습니다. ID {id}");
        }

        return data;
    }

    public T GetData<T>(uint id) where T : GameData
    {
        if (id == GameData.NoneId)
        {
            return null;
        }

        if (!dataDictionary.TryGetValue(id, out GameData data))
        {
            Debug.LogError($"등록되지 않은 데이터입니다. ID {id}");
            return null;
        }

        if (data is not T result)
        {
            Debug.LogError(
                $"ID {id} 타입 불일치. 요청 {typeof(T).Name}, 실제 {data.GetType().Name}");

            return null;
        }

        return result;
    }
}
