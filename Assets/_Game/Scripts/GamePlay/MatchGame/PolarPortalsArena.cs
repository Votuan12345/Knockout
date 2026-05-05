using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

public class PolarPortalsArena : ArenaController
{
    [Header("Portal")] 
    [SerializeField] private PortalManager portalManager;
    
    private readonly CustomShrinkStrategy _strategy = new();

    public override void Init(
        MatchGameController matchGameController,
        ArenaShrinkSystem shrinkSystem,
        IReadOnlyList<PenguinController> npcs,
        PenguinController player)
    {
        base.Init(matchGameController, shrinkSystem, npcs, player);
        _strategy.OnGroupDeactivated += OnGroupDeactivated;
        _strategy.OnRestart += OnRestart;
        _shrink.Init(platformGroup, _strategy);
        portalManager.Init();
    }

    protected override async UniTask HandleTurnEnd(int turn, CancellationToken token)
    {
        int cycle = turn % 3;

        if (cycle == 2)
        {
            _shrink.WarningNextGroup();
        }
        else if (cycle == 0)
        {
            await _shrink.ShrinkNext(_penguins, token);
        }
    }

    public override bool CheckShinkMap(int turn)
    {
        return turn % 3 == 0; 
    }
    
    private void OnGroupDeactivated(int groupId, float duration)
    {
        var cts = new CancellationTokenSource();
        portalManager.DeactivateGroup(groupId, duration, cts.Token)
            .ContinueWith(() => cts.Dispose())
            .Forget();
    }
    
    public override void OverrideBotBehaviors(
        IReadOnlyList<PenguinNpcController> aliveNpcs)
    {
        if (aliveNpcs.Count == 0) return;

        var portalPositions = portalManager.GetActivePortalPositions();
        if (portalPositions.Count == 0) return;

        // 1/3 NPC
        int portalBotCount = Mathf.Clamp(aliveNpcs.Count / 3, 1, 3);

        var indices = ShuffledIndices(aliveNpcs.Count);

        for (int i = 0; i < portalBotCount && i < indices.Length; i++)
        {
            var npc = aliveNpcs[indices[i]];

            Vector3 nearestPortal = GetNearestPortal(
                npc.transform.position, portalPositions);

            npc.SetBehavior(BotBehavior.Portal);
            npc.SetPortalTarget(nearestPortal);
        }
    }

    private static Vector3 GetNearestPortal(Vector3 from, List<Vector3> portals)
    {
        Vector3 nearest = portals[0];
        float   minDist = float.MaxValue;

        foreach (var p in portals)
        {
            float dist = (p - from).sqrMagnitude;
            if (dist < minDist)
            {
                minDist = dist;
                nearest = p;
            }
        }
        return nearest;
    }

    private static int[] ShuffledIndices(int count)
    {
        var indices = new int[count];
        for (int i = 0; i < count; i++) indices[i] = i;

        for (int i = count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (indices[i], indices[j]) = (indices[j], indices[i]);
        }
        return indices;
    }

    private void OnRestart()
    {
        portalManager.Restart();
    }

    private void OnDestroy()
    {
        _strategy.OnGroupDeactivated -= OnGroupDeactivated;
        _strategy.OnRestart -= OnRestart;
    }
}