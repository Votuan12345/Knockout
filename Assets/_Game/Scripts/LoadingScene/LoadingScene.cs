using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingScene : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image loadingBar;

    [Header("Timing")]
    [SerializeField] private float minLoadTime  = 8f;  
    [SerializeField] private float adsShowDelay = 7.85f;

    private CancellationTokenSource _cts;

    private void Start()
    {
        _cts = new CancellationTokenSource();
        RunLoading(_cts.Token).Forget();
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    private async UniTaskVoid RunLoading(CancellationToken token)
    {
        var sceneOp = SceneManager.LoadSceneAsync(SceneId.Home.ToString());
        sceneOp.allowSceneActivation = false; 
        
        await UniTask.WhenAll(
            ShowAds(token),
            FillLoadingBar(minLoadTime, token)
        );
        
        sceneOp.allowSceneActivation = true;
    }

    // =============================================
    // Ads
    // =============================================

    private async UniTask ShowAds(CancellationToken token)
    {
        await UniTask.Delay(
            TimeSpan.FromSeconds(adsShowDelay),
            cancellationToken: token
        );

        // ManagerAds.Instance.ShowAppOpenAd();
    }

    // =============================================
    // Loading Bar
    // =============================================

    private async UniTask FillLoadingBar(float duration, CancellationToken token)
    {
        loadingBar.fillAmount = 0f;

        await loadingBar
            .DOFillAmount(1f, duration)
            .SetEase(Ease.InOutQuad)
            .ToUniTask(cancellationToken: token);
    }
}