public struct SettingsData
{
    public float MasterVolume;
    public float BGMVolume;
    public float SFXVolume;
    public string Language;

    public static SettingsData Default => new SettingsData
    {
        MasterVolume = 1f,
        BGMVolume = 1f,
        SFXVolume = 1f,
        Language = "ko"
    };
}
