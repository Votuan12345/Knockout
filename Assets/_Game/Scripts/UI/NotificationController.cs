using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class NotificationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NotificationItemUI notificationItemPrefab;
    [SerializeField] private Transform      spawnPoint;

    [Header("Settings")]
    [SerializeField] private int poolSize = 3;

    private readonly Queue<NotificationData> _queue = new();
    private ObjectPool<NotificationItemUI>       _pool;
    private CancellationTokenSource          _cts;
    private bool                             _isPlaying;

    // =============================================
    // Init
    // =============================================

    private void Awake()
    {
        _pool = new ObjectPool<NotificationItemUI>(notificationItemPrefab, spawnPoint, poolSize);
        _cts  = new CancellationTokenSource();
    }

    // =============================================
    // Public API — gọi qua GameplayUIManager
    // =============================================

    public void Show(string message, NotificationType type = NotificationType.Normal)
    {
        _queue.Enqueue(new NotificationData { message = message, type = type });

        if (!_isPlaying)
            ProcessQueue(_cts.Token).Forget();
    }

    // =============================================
    // Internal
    // =============================================

    private async UniTaskVoid ProcessQueue(CancellationToken token)
    {
        _isPlaying = true;

        while (_queue.Count > 0)
        {
            var data       = _queue.Dequeue();
            var item       = _pool.Get();
            
            item.transform.position = spawnPoint.position;
            item.gameObject.SetActive(true);
            
            var tcs = new UniTaskCompletionSource();
            item.Play(data.message, data.type, n =>
            {
                _pool.Release(n);
                tcs.TrySetResult();
            });

            try
            {
                await tcs.Task.AttachExternalCancellation(token);
            }
            catch (OperationCanceledException) { break; }
        }

        _isPlaying = false;
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    // =============================================
    // Data
    // =============================================

    private struct NotificationData
    {
        public string           message;
        public NotificationType type;
    }
}