using System;
using UnityEngine;
using UnityEngine.UI;

public class AudioTabViewModel
{
    public float MasterVolume { get; private set; }
    public float BGMVolume { get; private set; }
    public float SFXVolume { get; private set; }

    public event Action OnChanged;

    public AudioTabViewModel()
    {
        SettingsData settings = SettingManager.Instance.Settings;
        MasterVolume = settings.MasterVolume;
        BGMVolume = settings.BGMVolume;
        SFXVolume = settings.SFXVolume;
    }

    public void Apply()
    {
        SettingManager.Instance.SetVolume(MasterVolume, BGMVolume, SFXVolume);
    }

    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);
        if (MasterVolume == value)
        {
            return;
        }

        MasterVolume = value;
        OnChanged?.Invoke();
    }

    public void SetBGMVolume(float value)
    {
        value = Mathf.Clamp01(value);
        if (BGMVolume == value)
        {
            return;
        }

        BGMVolume = value;
        OnChanged?.Invoke();
    }

    public void SetSFXVolume(float value)
    {
        value = Mathf.Clamp01(value);
        if (SFXVolume == value)
        {
            return;
        }

        SFXVolume = value;
        OnChanged?.Invoke();
    }
}

public class AudioTabView : SettingTabView
{
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider bgmVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    private AudioTabViewModel viewModel;

    public override void Setup()
    {
        /*if (masterVolumeSlider == null || bgmVolumeSlider == null || sfxVolumeSlider == null)
        {
            Debug.LogError("마스터, BGM, SFX 볼륨 슬라이더를 모두 연결하세요.", this);
            return;
        }

        viewModel ??= new AudioTabViewModel();
        base.Setup();
        Refresh();*/
    }

    public override void Apply()
    {
        viewModel?.Apply();
    }

    protected override void Bind()
    {
        viewModel.OnChanged += Refresh;
        masterVolumeSlider.onValueChanged.AddListener(viewModel.SetMasterVolume);
        bgmVolumeSlider.onValueChanged.AddListener(viewModel.SetBGMVolume);
        sfxVolumeSlider.onValueChanged.AddListener(viewModel.SetSFXVolume);
    }

    protected override void Unbind()
    {
        viewModel.OnChanged -= Refresh;

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.RemoveListener(viewModel.SetMasterVolume);
        }

        if (bgmVolumeSlider != null)
        {
            bgmVolumeSlider.onValueChanged.RemoveListener(viewModel.SetBGMVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.RemoveListener(viewModel.SetSFXVolume);
        }
    }

    private void Refresh()
    {
        masterVolumeSlider.SetValueWithoutNotify(viewModel.MasterVolume);
        bgmVolumeSlider.SetValueWithoutNotify(viewModel.BGMVolume);
        sfxVolumeSlider.SetValueWithoutNotify(viewModel.SFXVolume);
    }
}
