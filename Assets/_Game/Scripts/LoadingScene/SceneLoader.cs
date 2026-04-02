using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.SceneManagement;
using UnityEngine;
using System;

public class SceneLoader : Singleton<SceneLoader>
{
    private ISplashScreen _splash;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
    
    public void RegisterSplash(ISplashScreen splash)
    {
        _splash = splash;
    }

    public async UniTaskVoid LoadScene(
        SceneId sceneId,
        CancellationToken token = default)
    {
        // Hide Banner
        if(ManagerAds.ins != null) ManagerAds.ins.HideBannerGame();
        
        // ✅ Load scene + show splash song song
        var op = SceneManager.LoadSceneAsync(sceneId.ToString());
        op.allowSceneActivation = false;
        
        await UniTask.WhenAll(
            _splash?.Show(token) ?? UniTask.CompletedTask,
            WaitForSceneLoad(op, token)
        );
        
        op.allowSceneActivation = true;
        await UniTask.WaitUntil(() => op.isDone, cancellationToken: token);

        if (_splash != null) _splash.Hide();
        
        // Show Banner
        if(ManagerAds.ins != null) ManagerAds.ins.HideBannerGame();
    }

    private static async UniTask WaitForSceneLoad(AsyncOperation op, CancellationToken token)
    {
        while (op.progress < 0.9f)
            await UniTask.Yield(token);
    }
}