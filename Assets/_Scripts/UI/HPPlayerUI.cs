using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class HPPlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMesh;
    [SerializeField] private Slider slider;

    private PlayerHealthViewModel viewModel;

    public void Setup(PlayerHealthViewModel viewModel)
    {
        if (viewModel == null)
        {
            throw new ArgumentNullException(nameof(viewModel));
        }

        if (textMesh == null || slider == null)
        {
            throw new InvalidOperationException(
                "플레이어 체력 UI가 연결되지 않았습니다.");
        }

        Clear();
        this.viewModel = viewModel;

        if (isActiveAndEnabled)
        {
            Bind();
        }
    }

    private void OnEnable()
    {
        if (viewModel != null)
        {
            Bind();
        }
    }

    private void OnDisable()
    {
        Unbind();
    }

    private void Bind()
    {
        viewModel.OnHealthChanged -= UpdateHealth;
        viewModel.OnHealthChanged += UpdateHealth;

        UpdateHealth();
    }

    private void Unbind()
    {
        if (viewModel == null)
        {
            return;
        }

        viewModel.OnHealthChanged -= UpdateHealth;
    }

    public void Clear()
    {
        Unbind();
        viewModel = null;
    }

    private void UpdateHealth()
    {
        textMesh.text = viewModel.HealthText;
        slider.value = viewModel.HealthRatio;
    }
}
