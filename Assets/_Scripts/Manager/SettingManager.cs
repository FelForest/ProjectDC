using UnityEngine;

public class SettingManager : Singleton<SettingManager>
{
    public SettingsData Settings { get; private set; }

    public void Setup(SettingsData data)
    {
        base.Setup();

        if (Instance != this)
        {
            return;
        }

        Settings = ValidateSettings(data);
    }

    public void SetGeneral(string language, float battleSpeed, bool screenShake, bool vibration)
    {
        SettingsData data = Settings;
        data.Language = language;
        data.BattleSpeed = battleSpeed;
        data.ScreenShake = screenShake;
        data.Vibration = vibration;
        Settings = ValidateSettings(data);
    }

    public void SetVolume(float master, float bgm, float sfx)
    {
        SettingsData data = Settings;
        data.MasterVolume = master;
        data.BGMVolume = bgm;
        data.SFXVolume = sfx;
        Settings = ValidateSettings(data);

        SoundManager.Instance.ApplyVolume(Settings);
    }

    public void SaveSettings()
    {
        SaveManager.Instance.SaveSettings(Settings);
    }

    private SettingsData ValidateSettings(SettingsData data)
    {
        data.MasterVolume = Mathf.Clamp01(data.MasterVolume);
        data.BGMVolume = Mathf.Clamp01(data.BGMVolume);
        data.SFXVolume = Mathf.Clamp01(data.SFXVolume);

        if (string.IsNullOrWhiteSpace(data.Language))
        {
            data.Language = SettingsData.Default.Language;
        }

        if (!SettingsData.BattleSpeeds.Contains(data.BattleSpeed))
        {
            data.BattleSpeed = SettingsData.Default.BattleSpeed;
        }

        return data;
    }
}
