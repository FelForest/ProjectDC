using UnityEngine;

public sealed class UIManager : Singleton<UIManager>
{
    public override void Setup()
    {
        base.Setup();

        if (Instance != this)
        {
            return;
        }

        SetupPopup();
        SetupSetting();
        SetupLoading();
        SetupTooltip();
    }

    private void SetupPopup()
    {
        // 팝업 관리 초기화
        // 팝업 표시 순서 및 닫기 관리
    }

    private void SetupSetting()
    {
        // 설정창 초기화
        // SettingManager 연결
    }

    private void SetupLoading()
    {
        // 로딩 화면 초기화
    }

    private void SetupTooltip()
    {
        // 툴팁 초기화
    }
}
