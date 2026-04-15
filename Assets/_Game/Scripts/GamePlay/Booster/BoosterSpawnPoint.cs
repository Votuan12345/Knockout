using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class BoosterSpawnPoint : MonoBehaviour
{
    private const int RespawnDelayMs = 3000;
    
    private BoosterSpawner _spawner;
    private bool _isOccupied;
    private bool _isStopped;
    
    private CancellationTokenSource _respawnCts;

    public bool IsOccupied => _isOccupied;
    public bool IsStopped  => _isStopped;

    public void Init(BoosterSpawner spawner)
    {
        _spawner    = spawner;
        _isOccupied = false;
        _isStopped  = false;
    }

    public void SetOccupied(bool occupied) => _isOccupied = occupied;

    public void OnPickedUp()
    {
        _isOccupied = false;
        if (!_isStopped)
            StartRespawn();
    }

    public void StopRespawn()
    {
        _isStopped = true;
        CancelRespawn();
    }

    public void ResetPoint()
    {
        CancelRespawn();
        _isStopped  = false;
        _isOccupied = false;
    }

    private void StartRespawn()
    {
        CancelRespawn();
        _respawnCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        RespawnAfterDelay(_respawnCts.Token).Forget();
    }

    private void CancelRespawn()
    {
        _respawnCts?.Cancel();
        _respawnCts?.Dispose();
        _respawnCts = null;
    }

    private async UniTaskVoid RespawnAfterDelay(CancellationToken token)
    {
        try
        {
            await UniTask.Delay(RespawnDelayMs, cancellationToken: token);
            if (!_isStopped && !_isOccupied)
                _spawner.SpawnAt(this);
        }
        catch (System.OperationCanceledException) { }
    }

    private void OnDestroy() => CancelRespawn();

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = _isOccupied ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
#endif
}