using System;
using System.Collections.ObjectModel;

public struct SettingsData
{
    public float MasterVolume;
    public float BGMVolume;
    public float SFXVolume;
    public string Language;
    public float BattleSpeed;
    public bool ScreenShake;
    public bool Vibration;

    public static ReadOnlyCollection<float> BattleSpeeds { get; } =
        Array.AsReadOnly(new[]
        {
            1f,
            1.5f,
            2f
        });

    public static SettingsData Default => new SettingsData
    {
        MasterVolume = 1f,
        BGMVolume = 1f,
        SFXVolume = 1f,
        Language = "ko",
        BattleSpeed = 1f,
        ScreenShake = true,
        Vibration = true
    };
}
