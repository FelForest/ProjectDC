using System;
using TMPro;
using UnityEngine;

public sealed class CurrencyView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currencyText;

    private CurrencyViewModel viewModel;

    public void Setup(CurrencyViewModel viewModel)
    {
        if (viewModel == null)
        {
            throw new ArgumentNullException(nameof(viewModel));
        }

        if (currencyText == null)
        {
            throw new InvalidOperationException(
                "CurrencyText가 연결되지 않았습니다.");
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
        viewModel.OnCurrencyTextChanged -= UpdateCurrency;
        viewModel.OnCurrencyTextChanged += UpdateCurrency;

        UpdateCurrency(viewModel.CurrencyText);
    }

    private void Unbind()
    {
        if (viewModel == null)
        {
            return;
        }

        viewModel.OnCurrencyTextChanged -= UpdateCurrency;
    }

    public void Clear()
    {
        Unbind();
        viewModel = null;
    }

    private void UpdateCurrency(string text)
    {
        currencyText.text = text;
    }
}
