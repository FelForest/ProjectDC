using UnityEngine;

public class SaveManager : Singleton<SaveManager>
{
    public SettingsData LoadSettings()
    {
        SettingsData data = SettingsData.Default;

        data.MasterVolume = PlayerPrefs.GetFloat(Constants.Prefs.MasterVolume, data.MasterVolume);
        data.BGMVolume = PlayerPrefs.GetFloat(Constants.Prefs.BGMVolume, data.BGMVolume);
        data.SFXVolume = PlayerPrefs.GetFloat(Constants.Prefs.SFXVolume, data.SFXVolume);
        data.Language = PlayerPrefs.GetString(Constants.Prefs.Language, data.Language);

        return data;
    }
}
