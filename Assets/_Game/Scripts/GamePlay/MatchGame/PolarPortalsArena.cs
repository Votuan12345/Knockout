using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

public class PolarPortalsArena : ArenaController
{
    private readonly RandomShrinkStrategy _strategy = new(1);

    public override void Init(ArenaShrinkSystem shrinkSystem, IReadOnlyList<PenguinController> npcs, PenguinController player)
    {
        base.Init(shrinkSystem, npcs, player);
        _shrink.Init(platformGroup, _strategy);
    }

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        if (turn % 3 == 0)
            await _shrink.ShrinkNext(_penguins, token);
    }
}
