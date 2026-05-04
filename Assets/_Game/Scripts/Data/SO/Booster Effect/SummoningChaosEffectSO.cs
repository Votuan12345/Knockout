using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Penguin;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Summoning Chaos",
    fileName = "Summoning_ChaosEffect")]
public class SummoningChaosEffectSO : BoosterEffectSO
{
    [Header("Config")] 
    [SerializeField] private int meteorCount = 3;
    [SerializeField] private float warningDuration = 1.5f; 
    [SerializeField] private float meteorFallSpeed = 15f; 
    [SerializeField] private float spawnHeight = 20f;
    [SerializeField] private float groundCheckDist = 0.7f;
    [SerializeField] private LayerMask platformLayer;

    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        SpawnMeteors(context).Forget();
    }

    public override void OnTurnActive(BoosterContext context)
    {
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
    }

    // =============================================
    // Internal
    // =============================================

    private async UniTaskVoid SpawnMeteors(BoosterContext context)
    {
        var player = context.Player;
        
        var allPoints = context.Player.GetMeteorSpawnPoints();
        var validPoints = FilterValidPoints(allPoints);

        if (validPoints.Count == 0)
        {
            GameLogger.Log("[SummoningChaos] No valid spawn points");
            return;
        }
        
        var selected = PickRandomPoints(validPoints, meteorCount);
        
        var tasks = new List<UniTask>();
        foreach (var point in selected)
        {
            tasks.Add(SpawnOneMeteor(context, point, player.destroyCancellationToken));
        }

        await UniTask.WhenAll(tasks);
    }

    private async UniTask SpawnOneMeteor(
        BoosterContext context,
        Vector3 targetPos,
        System.Threading.CancellationToken token)
    {
        var meteor = context.Player.GetMeteor();
        if (meteor == null) return;
        
        meteor.ShowWarning(targetPos);
        
        await UniTask.Delay(
            System.TimeSpan.FromSeconds(warningDuration),
            ignoreTimeScale: false,
            cancellationToken: token);
        
        Vector3 spawnPos = targetPos + Vector3.up * spawnHeight;
        float fallTime = spawnHeight / meteorFallSpeed;

        meteor.Launch(spawnPos, targetPos, fallTime);
    }

    // =============================================
    // Helpers
    // =============================================

    private List<Vector3> FilterValidPoints(IReadOnlyList<Transform> points)
    {
        var result = new List<Vector3>();
        foreach (var p in points)
        {
            if (p == null) continue;
            if (HasGroundBelow(p.position))
                result.Add(p.position);
        }

        return result;
    }

    private bool HasGroundBelow(Vector3 point)
    {
        return Physics.Raycast(
            point + Vector3.up * 0.5f,
            Vector3.down,
            groundCheckDist,
            platformLayer);
    }

    private static List<Vector3> PickRandomPoints(List<Vector3> pool, int count)
    {
        var copy = new List<Vector3>(pool);
        var result = new List<Vector3>();

        count = Mathf.Min(count, copy.Count);
        for (int i = 0; i < count; i++)
        {
            int idx = Random.Range(0, copy.Count);
            result.Add(copy[idx]);
            copy.RemoveAt(idx);
        }

        return result;
    }
}