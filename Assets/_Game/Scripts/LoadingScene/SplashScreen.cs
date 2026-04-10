using System;
using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour, ISplashScreen
{
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Image loadingBar;
    [SerializeField] private float duration = 3f;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite defaultBackground;
    
    private void Awake()
    {
        loadingScreen.SetActive(false);
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SceneLoader.Instance.RegisterSplash(this);
    }

    public async UniTask Show(SplashConfig config, CancellationToken token)
    {
        if (config != null)
        {
            loadingText.SetText(config.LoadingName);
            backgroundImage.sprite = config.Background;
        }
        else
        {
            loadingText.SetText("Loading...");
            backgroundImage.sprite = defaultBackground;
        }
        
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