using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class SwitchButtonUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button button;
    [SerializeField] private Image background; 
    [SerializeField] private RectTransform handle;

    [Header("Text")]
    [SerializeField] private GameObject textOn;
    [SerializeField] private GameObject textOff;

    [Header("State")]
    [SerializeField] private bool isOn = true;

    [Header("Handle Position")]
    [SerializeField] private float onPosX = 40f;
    [SerializeField] private float offPosX = -40f;

    [Header("Color")]
    [SerializeField] private Color onColor = Color.white;
    [SerializeField] private Color offColor = Color.black;

    [Header("Animation")]
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private Ease ease = Ease.OutCubic;

    public Action<bool> OnValueChanged;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        button.onClick.AddListener(Toggle);

        RefreshInstant();
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(Toggle);
    }

    private void Toggle()
    {
        SetState(!isOn, true);
    }

    public void SetState(bool value, bool animate)
    {
        if (isOn == value)
            return;

        isOn = value;

        float targetX = isOn ? onPosX : offPosX;
        Color targetColor = isOn ? onColor : offColor;

        UpdateTextState();

        if (animate)
        {
            handle.DOAnchorPosX(targetX, duration)
                .SetEase(ease)
                .SetLink(gameObject)
                .SetUpdate(true);

            background.DOColor(targetColor, duration)
                .SetLink(gameObject)
                .SetUpdate(true);
        }
        else
        {
            SetHandlePosition(targetX);
            background.color = targetColor;
        }

        OnValueChanged?.Invoke(isOn);
    }

    private void RefreshInstant()
    {
        float x = isOn ? onPosX : offPosX;
        SetHandlePosition(x);
        background.color = isOn ? onColor : offColor;
        UpdateTextState();
    }

    private void SetHandlePosition(float x)
    {
        handle.anchoredPosition =
            new Vector2(x, handle.anchoredPosition.y);
    }

    private void UpdateTextState()
    {
        if (textOn != null)
            textOn.SetActive(isOn);

        if (textOff != null)
            textOff.SetActive(!isOn);
    }

    public bool IsOn => isOn;
}
