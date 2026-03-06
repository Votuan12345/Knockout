using UnityEngine;
using DG.Tweening;
using System;
using Cysharp.Threading.Tasks;

[RequireComponent(typeof(CanvasGroup))]
public class FadeUI : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private Tween currentTween;
    private FadeState fadeState = FadeState.Idle;

    private enum FadeState
    {
        Idle,
        FadingIn,
        FadingOut
    }

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void FadeIn(float duration = 0.5f, float delay = 0f, Action onComplete = null)
    => FadeInAsync(duration, delay, onComplete).Forget();

    public void FadeOut(float duration = 0.5f, float delay = 0f, Action onComplete = null)
        => FadeOutAsync(duration, delay, onComplete).Forget();

    public async UniTask FadeInAsync(float duration = 0.5f, float delay = 0f, Action onComplete = null)
    {
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            if (fadeState == FadeState.FadingIn)
                return;

            fadeState = FadeState.FadingIn;

            currentTween?.Kill();
            if (delay > 0f)
                await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: token);

            canvasGroup.gameObject.SetActive(true);
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 0f;

            currentTween = canvasGroup.DOFade(1f, duration).SetEase(Ease.Linear)
                .SetLink(canvasGroup.gameObject)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                });
        }
        catch (OperationCanceledException) { }
        finally
        {
            fadeState = FadeState.Idle;
        }
    }

    public async UniTask FadeOutAsync(float duration = 0.5f, float delay = 0f, Action onComplete = null)
    {
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            if (fadeState == FadeState.FadingOut)
                return;

            fadeState = FadeState.FadingOut;

            currentTween?.Kill();
            if (delay > 0f)
                await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: token);

            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = 1f;

            currentTween = canvasGroup.DOFade(0f, duration).SetEase(Ease.Linear)
                .SetLink(canvasGroup.gameObject)
                .OnComplete(() =>
                {
                    canvasGroup.gameObject.SetActive(false);
                    onComplete?.Invoke();
                });
        }
        catch (OperationCanceledException) { }
        finally
        {
            fadeState = FadeState.Idle;
        }
    }

    private void OnDestroy()
    {
        currentTween?.Kill();
    }
}
