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
        ArenaShrinkSystem                        shrinkSystem,
        IReadOnlyList<PenguinController>         npcs,
        PenguinController                        player)
    {
        base.Init(shrinkSystem, npcs, player);
        _strategy = new ScaleShrinkStrategy(scaleReducePerTurn, minScale);
        _shrink.Init(platformGroup, _strategy);
        
        jellySpawner.Init();
    }

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        await UniTask.WhenAll(
            _shrink.ShrinkNext(_penguins, token),
            jellySpawner.RandomizePositions(token)
        );
    }
}
