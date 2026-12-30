using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GeneralTabViewModel
{
    public string Language { get; private set; }

    public event Action OnChanged;

    public GeneralTabViewModel()
    {
        Language = SettingManager.Instance.Settings.Language;
    }

    public void Apply()
    {
        SettingManager.Instance.SetLanguage(Language);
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
}

public class GeneralTabView : SettingTabView
{
    [SerializeField] private TMP_Dropdown languageDropdown;
    [Tooltip("Dropdown 옵션과 같은 순서로 언어 코드를 입력하세요.")]
    [SerializeField] private string[] languageCodes;

    private GeneralTabViewModel viewModel;

    public override void Setup()
    {
        /*if (languageDropdown == null || languageCodes == null || languageCodes.Length == 0 ||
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

        viewModel ??= new GeneralTabViewModel();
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
        languageDropdown.onValueChanged.AddListener(OnLanguageSelected);
    }

    protected override void Unbind()
    {
        viewModel.OnChanged -= Refresh;

        if (languageDropdown != null)
        {
            languageDropdown.onValueChanged.RemoveListener(OnLanguageSelected);
        }
    }

    private void OnLanguageSelected(int index)
    {
        if (index >= 0 && index < languageCodes.Length)
        {
            viewModel.SetLanguage(languageCodes[index]);
        }
    }

    private void Refresh()
    {
        int index = Array.IndexOf(languageCodes, viewModel.Language);
        if (index < 0)
        {
            Debug.LogWarning($"등록되지 않은 언어 코드입니다. {viewModel.Language}", this);
            return;
        }

        languageDropdown.SetValueWithoutNotify(index);
    }
}
