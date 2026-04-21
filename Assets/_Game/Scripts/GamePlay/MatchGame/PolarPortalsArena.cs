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

    // =============================================
    // Khi 1 khu vực bị xóa → xóa portal thuộc khu vực đó
    // =============================================

    private void OnGroupDeactivated(int groupId, float duration)
    {
        var cts = new CancellationTokenSource();
        portalManager.DeactivateGroup(groupId, duration, cts.Token)
            .ContinueWith(() => cts.Dispose())
            .Forget();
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