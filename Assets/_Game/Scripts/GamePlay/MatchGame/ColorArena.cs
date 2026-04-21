using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;

public class ColorArena : ArenaController
{
    private readonly RandomShrinkStrategy _strategy = new(1);

    public override void Init(MatchGameController matchGameController, ArenaShrinkSystem shrinkSystem, IReadOnlyList<PenguinController> npcs, PenguinController player)
    {
        base.Init(matchGameController, shrinkSystem, npcs, player);
        _shrink.Init(platformGroup, _strategy);
    }

    protected override async UniTask HandleTurnEnd(int turn, CancellationToken token)
    {
        if (turn % 2 == 1)
            _shrink.WarningNextGroup();
        else
            await _shrink.ShrinkNext(_penguins, token);
    }

    public override bool CheckShinkMap(int turn)
    {
        return turn % 2 != 1;
    }
}