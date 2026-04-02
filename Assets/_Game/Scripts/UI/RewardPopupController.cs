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
    [SerializeField] private RewardPopup popupPrefab;
    [SerializeField] private Transform parent;

    [Header("Settings")]
    [SerializeField] private float delayBetween = 0.25f;
    [SerializeField] private int poolSize = 1;

    private readonly Queue<RewardData> _queue = new();
    private ObjectPool<RewardPopup> _pool;
    private CancellationTokenSource _cts;
    
    private bool _isPlaying;

    private void Awake()
    {
        _pool = new ObjectPool<RewardPopup>(popupPrefab, parent, poolSize);
        _cts = new CancellationTokenSource();
    }

    // ===== PUBLIC API =====
    [Button("Test")]
    public void Show(int amount, Sprite icon)
    {
        _queue.Enqueue(new RewardData
        {
            text = ZString.Concat("Knockout! +", amount), 
            icon = icon
        });

        if (!_isPlaying)
        {
            ProcessQueue().Forget();
        }
    }

    // ===== CORE =====
    private async UniTaskVoid ProcessQueue()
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
    
    private void ReturnToPool(RewardPopup popup)
    {
        _pool.Release(popup);
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    private struct RewardData
    {
        public string text;
        public Sprite icon;
    }
}