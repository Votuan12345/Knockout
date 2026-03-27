using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

public class PolarPortalsArena : ArenaController
{
    [Header("Portal")] [SerializeField] private PortalManager portalManager;

    [Header("Shrink Config")] [SerializeField]
    private int warningEveryTurn = 3;

    private readonly CustomShrinkStrategy _strategy = new();
    private int _turnCount = 0;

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

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        _turnCount++;
        
        if (_turnCount == warningEveryTurn - 1)
        {
            _shrink.WarningNextGroup();
        }
        else if (_turnCount == warningEveryTurn)
        {
            await _shrink.ShrinkNext(_penguins, token);
            _turnCount = 0;
        }
    }

    // =============================================
    // Khi 1 khu vực bị xóa → xóa portal thuộc khu vực đó
    // =============================================

    private void OnGroupDeactivated(int groupId)
    {
        var cts = new CancellationTokenSource();
        portalManager.DeactivateGroup(groupId, cts.Token)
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