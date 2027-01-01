using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class SaveManager : Singleton<SaveManager>
{
    private string savePath;

    public override void Setup()
    {
        base.Setup();

        if (Instance != this)
        {
            return;
        }

        savePath = Path.Combine(
            Application.persistentDataPath,
            Constants.Save.Folder);
    }

    #region Settings

    public void SaveSettings(SettingsData data)
    {
        PlayerPrefs.SetFloat(Constants.Prefs.MasterVolume, data.MasterVolume);
        PlayerPrefs.SetFloat(Constants.Prefs.BGMVolume, data.BGMVolume);
        PlayerPrefs.SetFloat(Constants.Prefs.SFXVolume, data.SFXVolume);
        PlayerPrefs.SetString(Constants.Prefs.Language, data.Language);
        PlayerPrefs.SetFloat(Constants.Prefs.BattleSpeed, data.BattleSpeed);
        PlayerPrefs.SetInt(Constants.Prefs.ScreenShake, data.ScreenShake ? 1 : 0);
        PlayerPrefs.SetInt(Constants.Prefs.Vibration, data.Vibration ? 1 : 0);
        PlayerPrefs.Save();
    }

    public SettingsData LoadSettings()
    {
        SettingsData data = SettingsData.Default;

        data.MasterVolume = PlayerPrefs.GetFloat(
            Constants.Prefs.MasterVolume, data.MasterVolume);

        data.BGMVolume = PlayerPrefs.GetFloat(
            Constants.Prefs.BGMVolume, data.BGMVolume);

        data.SFXVolume = PlayerPrefs.GetFloat(
            Constants.Prefs.SFXVolume, data.SFXVolume);

        data.Language = PlayerPrefs.GetString(
            Constants.Prefs.Language, data.Language);

        data.BattleSpeed = PlayerPrefs.GetFloat(
            Constants.Prefs.BattleSpeed, data.BattleSpeed);

        data.ScreenShake = PlayerPrefs.GetInt(
            Constants.Prefs.ScreenShake, data.ScreenShake ? 1 : 0) != 0;

        data.Vibration = PlayerPrefs.GetInt(
            Constants.Prefs.Vibration, data.Vibration ? 1 : 0) != 0;

        return data;
    }

    #endregion

    #region Run

    public bool HasRunSave()
    {
        return Exists(Constants.Save.CurrentRun);
    }

    public bool SaveRun(RunSaveData data)
    {
        if (!IsValidRun(data))
        {
            Debug.LogError("저장할 모험 데이터가 올바르지 않습니다.");
            return false;
        }

        return Save(Constants.Save.CurrentRun, data);
    }

    public async UniTask<RunSaveData> LoadRunAsync(
        CancellationToken token)
    {
        RunSaveData data = await LoadAsync<RunSaveData>(
            Constants.Save.CurrentRun, token);

        if (data == null)
        {
            return null;
        }

        if (!IsValidRun(data))
        {
            Debug.LogError(
                "모험 데이터가 손상되었거나 버전이 일치하지 않습니다.");

            return null;
        }

        return data;
    }

    public bool DeleteRun()
    {
        return Delete(Constants.Save.CurrentRun);
    }

    private bool IsValidRun(RunSaveData data)
    {
        return data != null
            && data.SaveVersion == Constants.Save.Version
            && !string.IsNullOrWhiteSpace(data.RunId)
            && Enum.IsDefined(typeof(SavePoint), data.SavePoint)
            && Enum.IsDefined(typeof(Difficulty), data.Difficulty)
            && data.VisitedRooms != null
            && data.Player != null
            && data.Player.CurrentHealth > 0
            && data.Player.Currency >= 0
            && data.Player.Bullets != null
            && data.Player.InventoryModuleIds != null
            && data.RewardModuleIds != null
            && (data.SavePoint != SavePoint.Reward
                || (data.RewardBulletId != GameData.NoneId
                    && data.RewardBulletPrice > 0)
                || data.RewardModuleIds.Count > 0);
    }

    #endregion

    #region JSON

    private bool Save<T>(string fileName, T data) where T : class
    {
        if (data == null)
        {
            Debug.LogError($"저장할 데이터가 없습니다. {fileName}");
            return false;
        }

        try
        {
            Directory.CreateDirectory(savePath);

            string path = Path.Combine(savePath, fileName);
            string tempPath = path + ".tmp";

            string json = JsonConvert.SerializeObject(
                data, Formatting.Indented);

            File.WriteAllText(tempPath, json);

            if (File.Exists(path))
            {
                File.Replace(tempPath, path, null);
            }
            else
            {
                File.Move(tempPath, path);
            }

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"JSON 저장 실패. {fileName}\n{e}");
            return false;
        }
    }

    private async UniTask<T> LoadAsync<T>(
        string fileName,
        CancellationToken token) where T : class
    {
        try
        {
            token.ThrowIfCancellationRequested();

            string path = Path.Combine(savePath, fileName);

            if (!File.Exists(path))
            {
                return null;
            }

            string json = await File.ReadAllTextAsync(path, token);

            token.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogError($"JSON 파일이 비어 있습니다. {fileName}");
                return null;
            }

            return JsonConvert.DeserializeObject<T>(json);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception e)
        {
            Debug.LogError($"JSON 불러오기 실패. {fileName}\n{e}");
            return null;
        }
    }

    private bool Exists(string fileName)
    {
        string path = Path.Combine(savePath, fileName);

        return File.Exists(path);
    }

    private bool Delete(string fileName)
    {
        try
        {
            string path = Path.Combine(savePath, fileName);

            File.Delete(path);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"파일 삭제 실패. {fileName}\n{e}");
            return false;
        }
    }

    #endregion
}
