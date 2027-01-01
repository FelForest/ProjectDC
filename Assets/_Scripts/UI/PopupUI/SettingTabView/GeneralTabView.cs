using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GeneralTabViewModel
{
    public string Language { get; private set; }

    public float BattleSpeed { get; private set; }
    public bool ScreenShake { get; private set; }
    public bool Vibration { get; private set; }

    public event Action OnChanged;

    public GeneralTabViewModel()
    {
        SettingsData settings = SettingManager.Instance.Settings;
        Language = settings.Language;
        BattleSpeed = settings.BattleSpeed;
        ScreenShake = settings.ScreenShake;
        Vibration = settings.Vibration;
    }

    public void Apply()
    {
        SettingManager.Instance.SetGeneral(Language, BattleSpeed, ScreenShake, Vibration);
    }

    public void SetLanguage(string language)
    {
        if (string.IsNullOrWhiteSpace(language) || Language == language)
        {
            return;
        }

        Language = language;
        OnChanged?.Invoke();
    }

    public void SetBattleSpeed(float value)
    {
        if (BattleSpeed == value)
        {
            return;
        }

        BattleSpeed = value;
        OnChanged?.Invoke();
    }

    public void SetScreenShake(bool value)
    {
        if (ScreenShake == value)
        {
            return;
        }

        ScreenShake = value;
        OnChanged?.Invoke();
    }

    public void SetVibration(bool value)
    {
        if (Vibration == value)
        {
            return;
        }

        Vibration = value;
        OnChanged?.Invoke();
    }
}

public class GeneralTabView : SettingTabView
{
    [SerializeField] private TMP_Dropdown languageDropdown;
    [Tooltip("Dropdown 옵션과 같은 순서로 언어 코드를 입력하세요.")]
    [SerializeField] private string[] languageCodes;

    [SerializeField] private TMP_Dropdown battleSpeedDropdown;
    [SerializeField] private Toggle screenShakeToggle;
    [SerializeField] private Toggle vibrationToggle;

    private GeneralTabViewModel viewModel;

    public override void Setup()
    {
        if (languageDropdown == null || battleSpeedDropdown == null ||
            screenShakeToggle == null || vibrationToggle == null)
        {
            Debug.LogError("일반 설정 UI 참조를 확인하세요.", this);
            return;
        }

        if (languageCodes == null || languageCodes.Length == 0 ||
            languageCodes.Length != languageDropdown.options.Count)
        {
            Debug.LogError("언어 Dropdown과 옵션별 언어 코드 설정을 확인하세요.", this);
            return;
        }

        for (int i = 0; i < languageCodes.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(languageCodes[i]) ||
                Array.IndexOf(languageCodes, languageCodes[i]) != i)
            {
                Debug.LogError($"언어 코드 [{i}]가 비어 있거나 중복되었습니다.", this);
                return;
            }
        }

        if (battleSpeedDropdown.options.Count != SettingsData.BattleSpeeds.Count)
        {
            Debug.LogError("전투 속도 Dropdown 옵션 개수를 확인하세요.", this);
            return;
        }

        viewModel ??= new GeneralTabViewModel();
        base.Setup();
        Refresh();
    }

    public override void Apply()
    {
        viewModel?.Apply();
    }

    protected override void Bind()
    {
        viewModel.OnChanged += Refresh;
        languageDropdown.onValueChanged.AddListener(OnLanguageSelected);
        battleSpeedDropdown.onValueChanged.AddListener(OnBattleSpeedSelected);
        screenShakeToggle.onValueChanged.AddListener(viewModel.SetScreenShake);
        vibrationToggle.onValueChanged.AddListener(viewModel.SetVibration);
    }

    protected override void Unbind()
    {
        viewModel.OnChanged -= Refresh;

        if (languageDropdown != null)
        {
            languageDropdown.onValueChanged.RemoveListener(OnLanguageSelected);
        }

        if (battleSpeedDropdown != null)
        {
            battleSpeedDropdown.onValueChanged.RemoveListener(OnBattleSpeedSelected);
        }

        if (screenShakeToggle != null)
        {
            screenShakeToggle.onValueChanged.RemoveListener(viewModel.SetScreenShake);
        }

        if (vibrationToggle != null)
        {
            vibrationToggle.onValueChanged.RemoveListener(viewModel.SetVibration);
        }
    }

    private void OnLanguageSelected(int index)
    {
        if (index >= 0 && index < languageCodes.Length)
        {
            viewModel.SetLanguage(languageCodes[index]);
        }
    }

    private void OnBattleSpeedSelected(int index)
    {
        if (index >= 0 && index < SettingsData.BattleSpeeds.Count)
        {
            viewModel.SetBattleSpeed(SettingsData.BattleSpeeds[index]);
        }
    }

    private void Refresh()
    {
        int index = Array.IndexOf(languageCodes, viewModel.Language);
        if (index < 0)
        {
            Debug.LogWarning($"등록되지 않은 언어 코드입니다. {viewModel.Language}", this);
        }
        else
        {
            languageDropdown.SetValueWithoutNotify(index);
        }

        int speedIndex = SettingsData.BattleSpeeds.IndexOf(viewModel.BattleSpeed);
        if (speedIndex >= 0)
        {
            battleSpeedDropdown.SetValueWithoutNotify(speedIndex);
        }

        screenShakeToggle.SetIsOnWithoutNotify(viewModel.ScreenShake);
        vibrationToggle.SetIsOnWithoutNotify(viewModel.Vibration);
    }
}
