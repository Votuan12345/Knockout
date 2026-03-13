using System;
using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour, ISplashScreen
{
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Image loadingBar;
    [SerializeField] private float duration = 3f;

    private void Awake()
    {
        loadingScreen.SetActive(false);
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SceneLoader.Instance.RegisterSplash(this);
    }

    public async UniTask Show(CancellationToken token)
    {
        loadingBar.fillAmount = 0;
        loadingScreen.SetActive(true);
        
        await loadingBar
            .DOFillAmount(1f, duration)
            .SetEase(Ease.InQuad)
            .ToUniTask(cancellationToken: token);
    }

    public void Hide()
    {
        loadingScreen.SetActive(false);
    }
}