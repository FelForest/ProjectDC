using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum SettingTabType
{
    General,
    Audio,
    Graphics,
    Control
}

[Serializable]
public class SettingTab
{
    public SettingTabType type;
    public TabButton button;
    public SettingTabView view;

    [NonSerialized] public UnityAction onClick;
}

public class SettingPopup : PopupUI
{
    [SerializeField] private Button applyButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private SettingTabType defaultTab;
    [SerializeField] private SettingTab[] tabs;

    private SettingTab currentTab;

    protected override void Bind()
    {
        SettingTab initialTab = ValidateTabs();
        applyButton.onClick.AddListener(ApplySettings);
        closeButton.onClick.AddListener(CloseSettingPopup);

        foreach (SettingTab tab in tabs)
        {
            tab.view.Setup();
            tab.view.Hide();
            tab.button.SetSelected(false);
            tab.onClick = () => SelectTab(tab);
            tab.button.AddListener(tab.onClick);
        }

        SelectTab(initialTab);
    }

    private SettingTab ValidateTabs()
    {
        if (applyButton == null || closeButton == null || applyButton == closeButton || tabs == null || tabs.Length == 0)
        {
            throw new InvalidOperationException("설정창의 적용 버튼, 닫기 버튼과 탭 목록을 확인하세요.");
        }

        var types = new HashSet<SettingTabType>();
        var buttons = new HashSet<Button>();
        buttons.Add(applyButton);
        buttons.Add(closeButton);
        var views = new HashSet<SettingTabView>();
        SettingTab initialTab = null;

        for (int i = 0; i < tabs.Length; i++)
        {
            SettingTab tab = tabs[i];
            if (tab == null || tab.button == null || !tab.button.IsConfigured || tab.view == null)
            {
                throw new InvalidOperationException($"설정 탭 [{i}]의 Button, LayoutElement, Icon 또는 View 연결을 확인하세요.");
            }

            if (!types.Add(tab.type) || !buttons.Add(tab.button.TargetButton) || !views.Add(tab.view))
            {
                throw new InvalidOperationException($"설정 탭 [{i}]의 타입, 버튼 또는 View가 중복되었습니다.");
            }

            if (tab.type == defaultTab)
            {
                initialTab = tab;
            }
        }

        if (initialTab == null)
        {
            Debug.LogWarning($"기본 탭 {defaultTab}이 없어 첫 번째 탭을 표시합니다.", this);
            initialTab = tabs[0];
        }

        return initialTab;
    }

    protected override void Unbind()
    {
        if (applyButton != null)
        {
            applyButton.onClick.RemoveListener(ApplySettings);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(CloseSettingPopup);
        }

        if (tabs == null)
        {
            return;
        }

        foreach (SettingTab tab in tabs)
        {
            if (tab == null)
            {
                continue;
            }

            if (tab.button != null && tab.onClick != null)
            {
                tab.button.RemoveListener(tab.onClick);
            }

            tab.onClick = null;

            // 한 번도 활성화되지 않은 페이지도 구독을 해제한다.
            if (tab.view != null)
            {
                tab.view.Release();
            }
        }
    }

    private void ApplySettings()
    {
        foreach (SettingTab tab in tabs)
        {
            tab.view.Apply();
        }

        SettingManager.Instance.SaveSettings();
    }

    private void CloseSettingPopup()
    {
        UIManager.Instance.ClosePopup(this);
    }

    private void SelectTab(SettingTab tab)
    {
        if (currentTab == tab)
        {
            return;
        }

        tab.view.Show();
        tab.button.SetSelected(true);

        if (currentTab != null)
        {
            currentTab.view.Hide();
            currentTab.button.SetSelected(false);
        }

        currentTab = tab;
    }
}
