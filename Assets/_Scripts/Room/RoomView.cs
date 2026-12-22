using System;
using UnityEngine;
using UnityEngine.UI;

public enum RoomSelectionState
{
    Locked,    // 선택 불가
    Available, // 선택 가능
    Selected,  // 현재 위치
    Visited    // 방문 완료
}

[RequireComponent(typeof(RectTransform), typeof(Button))]
public class RoomView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private GameObject selectedIndicator;
    [SerializeField] private Color lockedColor = new Color(0.4f, 0.4f, 0.4f, 0.6f);
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(1f, 0.8f, 0.25f);

    [SerializeField] private Color visitedColor = new Color(0.35f, 0.85f, 0.75f, 1f);

    private Button _button;
    private bool _isSetup;

    public RoomInfo Info { get; private set; }
    public RoomSelectionState SelectionState { get; private set; }
    public event Action<int> OnSelected;

    private void Awake()
    {
        ResolveReferences();
        _button.interactable = false;
    }

    private void OnEnable()
    {
        ResolveReferences();
        _button.onClick.AddListener(HandleClick);
        ApplySelectionState();
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(HandleClick);
    }

    public void Setup(RoomInfo info, RoomIconSet icons,
        RoomSelectionState selectionState = RoomSelectionState.Locked)
    {
        if (icons == null)
        {
            throw new ArgumentNullException(nameof(icons));
        }

        ResolveReferences();
        if (icon == null)
        {
            throw new InvalidOperationException("RoomView에 아이콘 Image를 연결해야 합니다.");
        }

        Info = info;
        icon.sprite = icons.GetSprite(info.Type);
        icon.preserveAspect = true;
        if (_button.targetGraphic == null)
        {
            _button.targetGraphic = icon;
        }
        _isSetup = true;
        SetSelectionState(selectionState);
    }

    public void SetSelectionState(RoomSelectionState state)
    {
        if (!Enum.IsDefined(typeof(RoomSelectionState), state))
        {
            throw new ArgumentOutOfRangeException(nameof(state));
        }
        SelectionState = state;
        ResolveReferences();
        ApplySelectionState();
    }

    private void ResolveReferences()
    {
        if (_button == null)
        {
            _button = GetComponent<Button>();
        }
        if (icon == null)
        {
            icon = GetComponentInChildren<Image>(true);
        }
    }

    private void ApplySelectionState()
    {
        // 버튼 기본 전환이 상태별 색상을 덮어쓰지 않도록 직접 표시를 관리한다.
        _button.transition = Selectable.Transition.None;
        _button.interactable = _isSetup && SelectionState == RoomSelectionState.Available;
        if (icon != null)
        {
            switch (SelectionState)
            {
                case RoomSelectionState.Available:
                    icon.color = availableColor;
                    break;
                case RoomSelectionState.Visited:
                    icon.color = visitedColor;
                    break;
                case RoomSelectionState.Selected:
                    icon.color = selectedColor;
                    break;
                default:
                    icon.color = lockedColor;
                    break;
            }
        }
        if (selectedIndicator != null)
        {
            selectedIndicator.SetActive(_isSetup && SelectionState == RoomSelectionState.Selected);
        }
    }

    private void HandleClick()
    {
        if (!_isSetup || SelectionState != RoomSelectionState.Available)
        {
            return;
        }
        OnSelected?.Invoke(Info.Id);
    }
}
