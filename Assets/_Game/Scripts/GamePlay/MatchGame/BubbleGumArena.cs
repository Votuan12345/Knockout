using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

public class BubbleGumArena : ArenaController
{
    [Header("Shrink Config")]
    [SerializeField] private float scaleReducePerTurn = 0.1f;
    [SerializeField] private float minScale           = 0.1f;

    [Header("Jelly")]
    [SerializeField] private JellySpawner jellySpawner;

    private ScaleShrinkStrategy _strategy;

    public override void Init(
        MatchGameController matchGameController,
        ArenaShrinkSystem                shrinkSystem,
        IReadOnlyList<PenguinController> npcs,
        PenguinController                player)
    {
        base.Init(matchGameController, shrinkSystem, npcs, player);
        _strategy = new ScaleShrinkStrategy(scaleReducePerTurn, minScale);
        _shrink.Init(platformGroup, _strategy);
        
        jellySpawner.Init(matchGameController, _penguins);
    }

    protected override async UniTask HandleTurnEnd(int turn, CancellationToken token)
    {
        await jellySpawner.HideAll(token);

        await _shrink.ShrinkNext(_penguins, token);

        await jellySpawner.ShowAtRandomPositions(token);
    }

    public override bool CheckShinkMap(int turn)
    {
        return true;
    }
}