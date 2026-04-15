using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.SceneManagement;
using UnityEngine;
using System;

public class SceneLoader : Singleton<SceneLoader>
{
    [SerializeField] private MapLoadingDatabaseSO mapLoadingDatabase;
    private ISplashScreen _splash;
    private bool isLoading = false;
    
    public event Action OnBeforeLoadScene;
    private CancellationToken token => this.GetCancellationTokenOnDestroy();
    
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
    
    public void RegisterSplash(ISplashScreen splash)
    {
        _splash = splash;
    }

    public async UniTaskVoid LoadScene(SceneId sceneId)
    {
        if (isLoading)
        {
            Debug.LogWarning($"[SceneLoader] {sceneId} is already loading");
            return;
        }
        isLoading = true;
        
        OnBeforeLoadScene?.Invoke();
        
        var op = SceneManager.LoadSceneAsync(sceneId.ToString());
        op.allowSceneActivation = false;
    
        SplashConfig splashConfig = null;
        
        if (sceneId == SceneId.Gameplay && GameManager.Instance != null)
        {
            var mapConfig = mapLoadingDatabase.Get(GameManager.Instance.CurrentMapId);
            if (mapConfig != null)
                splashConfig = SplashConfig.Map(mapConfig.LoadingBackground, mapConfig.DisplayName);
        }
        
        var showTask = _splash != null
            ? _splash.Show(splashConfig, token)
            : UniTask.CompletedTask;

        await UniTask.WhenAll(showTask, WaitForSceneLoad(op, token));

        op.allowSceneActivation = true;
        await UniTask.WaitUntil(() => op.isDone, cancellationToken: token);

        if (_splash != null) _splash.Hide();
        isLoading = false;
    }

    private static async UniTask WaitForSceneLoad(AsyncOperation op, CancellationToken token)
    {
        while (op.progress < 0.9f)
            await UniTask.Yield(token);
    }
}