// =============================================
// SceneLoader.cs — Singleton, quản lý toàn bộ việc load scene
// =============================================
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.SceneManagement;
using UnityEngine;
using System;

public class SceneLoader : Singleton<SceneLoader>
{
    // Splash UI inject vào từ ngoài
    private ISplashScreen _splash;

    public void RegisterSplash(ISplashScreen splash)
    {
        _splash = splash;
    }

    /// <summary>
    /// Load scene mới, show splash trong lúc chờ
    /// </summary>
    public async UniTaskVoid LoadScene(
        SceneId sceneId,
        CancellationToken token = default)
    {
        // Show splash trước
        if (_splash != null)
            await _splash.Show(token);

        // Load scene mới async
        var op = SceneManager.LoadSceneAsync(sceneId.ToString());
        op.allowSceneActivation = false;

        // Chờ load xong (90%)
        while (op.progress < 0.9f)
        {
            await UniTask.Yield(token);
        }

        // Activate scene
        op.allowSceneActivation = true;

        // Chờ scene active hoàn toàn
        await UniTask.WaitUntil(() => op.isDone, cancellationToken: token);

        // Hide splash sau khi scene đã ready
        if (_splash != null)
            await _splash.Hide(token);
    }
}