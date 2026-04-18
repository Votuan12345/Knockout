using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

public class RewardPopupController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] protected RewardPopup popupPrefab;
    [SerializeField] protected Transform parent;

    [Header("Settings")]
    [SerializeField] protected float delayBetween = 0.25f;
    [SerializeField] protected int poolSize = 1;

    protected readonly Queue<RewardData> _queue = new();
    protected ObjectPool<RewardPopup> _pool;
    protected CancellationTokenSource _cts;
    
    protected bool _isPlaying;

    protected virtual void Awake()
    {
        _pool = new ObjectPool<RewardPopup>(popupPrefab, parent, poolSize);
        _cts = new CancellationTokenSource();
    }

    // ===== PUBLIC API =====
    [Button("Test")]
    public virtual void Show(string value, Sprite icon)
    {
        _queue.Enqueue(new RewardData
        {
            text  = value, 
            icon = icon
        });

        if (!_isPlaying)
        {
            ProcessQueue().Forget();
        }
    }

    // ===== CORE =====
    protected virtual async UniTaskVoid ProcessQueue()
    {
        _isPlaying = true;

        while (_queue.Count > 0)
        {
            var data = _queue.Dequeue();
            var popup = _pool.Get();
            
            popup.gameObject.SetActive(true);
            popup.Play(data.text, data.icon, ReturnToPool);
            
            await UniTask.Delay(TimeSpan.FromSeconds(delayBetween), cancellationToken: _cts.Token);
        }

        _isPlaying = false;
    }
    
    protected virtual void ReturnToPool(RewardPopup popup)
    {
        _pool.Release(popup);
    }

    protected virtual void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    protected struct RewardData
    {
        public string text;
        public Sprite icon;
    }
}