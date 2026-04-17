using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

public enum NotificationType { Normal, Warning }

public class NotificationItemUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private CanvasGroup     canvasGroup;

    [Header("Colors")]
    [SerializeField] private Color normalColor  = Color.white;
    [SerializeField] private Color warningColor = Color.red;

    [Header("Animation")]
    [SerializeField] private float holdDuration  = 1.4f;
    [SerializeField] private float floatDistance = 60f;
    [SerializeField] private float fadeDuration  = 0.5f;

    private Action<NotificationItemUI> _onComplete;

    // =============================================
    // Public API
    // =============================================

    public void Play(string message, NotificationType type, Action<NotificationItemUI> onComplete)
    {
        _onComplete = onComplete;

        messageText.text  = message;
        messageText.color = type == NotificationType.Warning ? warningColor : normalColor;

        // Reset state
        canvasGroup.alpha         = 1f;
        transform.localPosition   = Vector3.zero;

        gameObject.SetActive(true);

        PlaySequence().Forget();
    }

    // =============================================
    // Internal
    // =============================================

    private async UniTaskVoid PlaySequence()
    {
        var token = destroyCancellationToken;

        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(holdDuration), cancellationToken: token);
            
            var moveTask = transform
                .DOLocalMoveY(transform.localPosition.y + floatDistance, fadeDuration)
                .SetEase(Ease.OutQuad)
                .ToUniTask(cancellationToken: token);

            var fadeTask = canvasGroup
                .DOFade(0f, fadeDuration)
                .SetEase(Ease.InQuad)
                .ToUniTask(cancellationToken: token);

            await UniTask.WhenAll(moveTask, fadeTask);
        }
        catch (OperationCanceledException) { }

        _onComplete?.Invoke(this);
    }
}