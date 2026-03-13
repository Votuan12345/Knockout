// =============================================
// SplashScreen.cs — UI Overlay, dùng DOTween fade
// =============================================
using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using UnityEngine;

public class SplashScreen : MonoBehaviour, ISplashScreen
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.4f;

    private void Awake()
    {
        canvasGroup.alpha          = 0f;
        canvasGroup.blocksRaycasts = false;
        DontDestroyOnLoad(gameObject);

        // ✅ Tự đăng ký với SceneLoader
        SceneLoader.Instance.RegisterSplash(this);
    }

    public async UniTask Show(CancellationToken token)
    {
        canvasGroup.blocksRaycasts = true;
        await canvasGroup
            .DOFade(1f, fadeDuration)
            .SetEase(Ease.OutQuad)
            .ToUniTask(cancellationToken: token);
    }

    public async UniTask Hide(CancellationToken token)
    {
        await canvasGroup
            .DOFade(0f, fadeDuration)
            .SetEase(Ease.InQuad)
            .ToUniTask(cancellationToken: token);
        canvasGroup.blocksRaycasts = false;
    }
}