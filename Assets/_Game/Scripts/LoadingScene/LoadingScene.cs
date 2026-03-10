using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScene : MonoBehaviour
{
    [SerializeField] private float delayTime = 8f;
    [SerializeField] private Image loadingBar;

    private void Start()
    {
        LoadSceneWithDelay();

        LoadAds().Forget();
    }

    private void LoadSceneWithDelay()
    {
        var asyncOp = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
        asyncOp.allowSceneActivation = false;

        loadingBar.DOFillAmount(1f, delayTime)
           .OnComplete(() =>
           {
               asyncOp.allowSceneActivation = true;
           });
    }

    private async UniTask LoadAds()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(delayTime - 0.15f));
        
        // if(ManagerAds.ins == null) return;
        // if(ManagerAds.ins.enableAds)
        //     ManagerAds.ins.ShowAppOpenAd();
    }
}
