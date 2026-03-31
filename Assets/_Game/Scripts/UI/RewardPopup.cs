using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class RewardPopup : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private TMP_Text text;
    [SerializeField] private Image icon;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform rect;

    [Header("Anim Settings")]
    [SerializeField] private float moveY = 100f;
    [SerializeField] private float duration = 1f;
    [SerializeField] private float popScale = 1.2f;
    [SerializeField] private float delay = 0.25f;
    
    private Sequence _seq;

    public void Play(string value, Sprite iconSprite, Action<RewardPopup> onComplete)
    {
        text.text = value;
        icon.sprite = iconSprite;

        // reset state
        rect.localScale = Vector3.zero;
        canvasGroup.alpha = 1f;

        Vector2 startPos = rect.anchoredPosition;
        Vector2 endPos = startPos + new Vector2(0, moveY);

        _seq?.Kill();
        _seq = DOTween.Sequence();
        _seq.SetLink(gameObject);
        
        // pop scale
        _seq.Append(rect.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
        _seq.AppendInterval(delay);
        // move + fade
        _seq.Append(rect.DOAnchorPos(endPos, duration).SetEase(Ease.OutCubic));
        _seq.Join(canvasGroup.DOFade(0f, duration));

        _seq.OnComplete(() =>
        {
            rect.anchoredPosition = startPos;
            onComplete?.Invoke(this);
        });
    }

    private void OnDisable()
    {
        _seq?.Kill();
    }
}