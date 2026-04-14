using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class BlinkEffect : MonoBehaviour
{
    [SerializeField] private float blinkDuration = 0.2f;
    [SerializeField] private GameObject target;

    private CancellationTokenSource _cts;
    
    public void StartBlinking()
    {
        if(_cts != null) return; // Already blinking

        target?.SetActive(true);
        
        _cts = new CancellationTokenSource();
       BlinkAsync(_cts.Token).Forget();
    }

    private async UniTaskVoid BlinkAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await UniTask.Delay(System.TimeSpan.FromSeconds(blinkDuration), cancellationToken: token);
            if (target != null) target.SetActive(!target.activeSelf);
        }
    }
    
    public void StopBlinking()
    {
        target?.SetActive(false);
        
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    private void OnDisable()
    {
        StopBlinking();
    }

    private void OnDestroy()
    {
        StopBlinking();
    }
}
