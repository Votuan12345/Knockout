using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class BubbleGumArena : ArenaController
{
    [Header("BubbleGum Shrink Config")]
    [SerializeField] private float scaleReducePerTurn = 0.1f;
    [SerializeField] private float minScale           = 0.1f;

    private ScaleShrinkStrategy _strategy;

    public override void Init(
        ArenaShrinkSystem shrinkSystem,
        System.Collections.Generic.IReadOnlyList<Game.Penguin.PenguinController> npcs,
        Game.Penguin.PenguinController player)
    {
        base.Init(shrinkSystem, npcs, player);

        _strategy = new ScaleShrinkStrategy(scaleReducePerTurn, minScale);
        _shrink.Init(platformGroup, _strategy);
    }

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        await _shrink.ShrinkNext(_penguins, token);
    }
}
