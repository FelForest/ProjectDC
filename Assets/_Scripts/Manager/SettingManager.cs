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

    private SettingsData ValidateSettings(SettingsData data)
    {
        data.MasterVolume = Mathf.Clamp01(data.MasterVolume);
        data.BGMVolume = Mathf.Clamp01(data.BGMVolume);
        data.SFXVolume = Mathf.Clamp01(data.SFXVolume);

        if (string.IsNullOrWhiteSpace(data.Language))
        {
            data.Language = SettingsData.Default.Language;
        }

        return data;
    }
}
