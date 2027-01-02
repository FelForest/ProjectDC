using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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

    public bool SaveRun(RunSaveData data, GameDatabase database)
    {
        return RunSaveValidator.Validate(data, database) == RunLoadStatus.Success &&
            Save(Constants.Save.CurrentRun, data);
    }

    public async UniTask<RunLoadResult> LoadRunAsync(GameDatabase database, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        try
        {
            string path = Path.Combine(savePath, Constants.Save.CurrentRun);
            string json = await File.ReadAllTextAsync(path, token);
            token.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(json))
            {
                return new RunLoadResult(RunLoadStatus.EmptyFile);
            }

            // 필드 초기값이 누락된 버전이나 슬롯을 정상 데이터로 가리지 않게 한다.
            var root = JObject.Parse(json, new JsonLoadSettings
            {
                DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
            });
            var version = root[nameof(RunSaveData.SaveVersion)];
            if (version == null || version.Type != JTokenType.Integer)
            {
                return new RunLoadResult(RunLoadStatus.InvalidData);
            }

            if (version.ToObject<int>() != Constants.Save.Version)
            {
                return new RunLoadResult(RunLoadStatus.VersionMismatch);
            }

            RunSaveData data = root.ToObject<RunSaveData>();
            return new RunLoadResult(RunSaveValidator.Validate(data, database), data);
        }
        catch (FileNotFoundException)
        {
            return new RunLoadResult(RunLoadStatus.NotFound);
        }
        catch (DirectoryNotFoundException)
        {
            return new RunLoadResult(RunLoadStatus.NotFound);
        }
        catch (JsonSerializationException)
        {
            return new RunLoadResult(RunLoadStatus.InvalidData);
        }
        catch (JsonException)
        {
            return new RunLoadResult(RunLoadStatus.InvalidJson);
        }
        catch (Exception e) when (e is FormatException || e is OverflowException || e is ArgumentException)
        {
            return new RunLoadResult(RunLoadStatus.InvalidData);
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            Debug.LogWarning(e.Message);
            return new RunLoadResult(RunLoadStatus.ReadFailed);
        }
    }

    public bool DeleteRun()
    {
        return Delete(Constants.Save.CurrentRun);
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
            Debug.LogWarning($"JSON 저장 실패. {fileName}\n{e}");
            return false;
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
