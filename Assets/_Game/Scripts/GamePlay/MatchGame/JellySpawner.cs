using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using Game.Penguin;
using UnityEngine;
using Random = UnityEngine.Random;

public class JellySpawner : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private Jelly       jellyPrefab;
    [SerializeField] private int         jellyCount          = 2;
    [SerializeField] private float       showDuration        = 0.5f;
    [SerializeField] private float       hideDuration        = 0.3f;
    [SerializeField] private float       penguinSafeRadius   = 1.5f;
    [SerializeField] private int         maxRetry            = 10;

    [Header("Spawn Bounds")]
    [SerializeField] private Platform platform;

    private readonly List<Jelly> _jellies       = new();
    private IReadOnlyList<PenguinController> _penguins;

    private MatchGameController matchGameController;
    // =============================================
    // Init
    // =============================================

    public void Init(MatchGameController matchGameController, IReadOnlyList<PenguinController> penguins)
    {
        this.matchGameController = matchGameController;
        _penguins = penguins;

        for (int i = 0; i < jellyCount; i++)
        {
            var jelly = Instantiate(jellyPrefab, transform);
            jelly.gameObject.SetActive(false);
            _jellies.Add(jelly);
        }

        matchGameController.OnTakeSnapshot += TakeSnapshot;
        matchGameController.OnRevive += RestoreSnapshot;
        matchGameController.OnRestartGame += Restart;
    }
    
    public async UniTask HideAll(CancellationToken token)
    {
        var tasks = new List<UniTask>();

        foreach (var jelly in _jellies)
        {
            if (!jelly.gameObject.activeSelf) continue;
            tasks.Add(HideJelly(jelly, token));
        }

        if (tasks.Count > 0)
            await UniTask.WhenAll(tasks);
    }

    private async UniTask HideJelly(Jelly jelly, CancellationToken token)
    {
        await jelly.transform
            .DOScale(Vector3.zero, hideDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);

        jelly.gameObject.SetActive(false);
        jelly.transform.localScale = jelly.OriginalScale;
    }
    
    public async UniTask ShowAtRandomPositions(CancellationToken token)
    {
        var tasks = new List<UniTask>();

        foreach (var jelly in _jellies)
            tasks.Add(ShowJellyAtRandom(jelly, token));

        await UniTask.WhenAll(tasks);
    }

    private async UniTask ShowJellyAtRandom(Jelly jelly, CancellationToken token)
    {
        Vector3 newPos = GetSafeRandomPosition();

        jelly.transform.position   = newPos;
        jelly.transform.localScale = Vector3.zero;
        jelly.gameObject.SetActive(true);

        await jelly.transform
            .DOScale(jelly.OriginalScale, showDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);
    }

    // =============================================
    // Random vị trí tránh penguin
    // =============================================

    private Vector3 GetSafeRandomPosition(float padding = 1.5f)
    {
        for (int i = 0; i < maxRetry; i++)
        {
            Vector3 pos = GetRandomPositionOnPlatform(padding);

            if (IsSafeFromPenguins(pos))
                return pos;
        }

        // Fallback nếu không tìm được vị trí an toàn
        return GetRandomPositionOnPlatform(padding);
    }

    private bool IsSafeFromPenguins(Vector3 pos)
    {
        if (_penguins == null) return true;

        foreach (var penguin in _penguins)
        {
            if (penguin == null || !penguin.IsAlive) continue;

            float dist = Vector3.Distance(
                new Vector3(pos.x, 0f, pos.z),
                new Vector3(penguin.Rigidbody.position.x, 0f, penguin.Rigidbody.position.z)
            );

            if (dist < penguinSafeRadius) return false;
        }

        return true;
    }

    private Vector3 GetRandomPositionOnPlatform(float padding = 1f)
    {
        Bounds bounds = platform.GetCurrentBounds();

        float x = Random.Range(bounds.min.x + padding, bounds.max.x - padding);
        float z = Random.Range(bounds.min.z + padding, bounds.max.z - padding);

        return new Vector3(x, bounds.max.y, z);
    }

    // =============================================
    // Snapshot / Restore (Revive)
    // =============================================

    private List<Vector3> _snapshotPositions = new();
    private List<bool>    _snapshotActives   = new();

    private void TakeSnapshot()
    {
        _snapshotPositions.Clear();
        _snapshotActives.Clear();
        
        foreach (var jelly in _jellies)
        {
            _snapshotPositions.Add(jelly.transform.position);
            _snapshotActives.Add(jelly.gameObject.activeSelf);
        }
    }

    private void RestoreSnapshot()
    {
        for (int i = 0; i < _jellies.Count; i++)
        {
            DOTween.Kill(_jellies[i].transform);

            _jellies[i].transform.position   = _snapshotPositions[i];
            _jellies[i].transform.localScale  = _jellies[i].OriginalScale;
            _jellies[i].gameObject.SetActive(_snapshotActives[i]);
        }
    }

    // =============================================
    // Restart
    // =============================================

    private void Restart()
    {
        foreach (var jelly in _jellies)
        {
            DOTween.Kill(jelly.transform);
            jelly.transform.localScale = jelly.OriginalScale;
            jelly.gameObject.SetActive(false);
        }

        _snapshotPositions.Clear();
        _snapshotActives.Clear();
    }

    private void OnDestroy()
    {
        matchGameController.OnTakeSnapshot -= TakeSnapshot;
        matchGameController.OnRevive -= RestoreSnapshot;
        matchGameController.OnRestartGame -= Restart;
    }
}