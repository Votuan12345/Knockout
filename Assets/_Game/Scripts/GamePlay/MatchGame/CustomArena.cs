using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

public class CustomArena : ArenaController
{
    [SerializeField] protected List<ShrinkStep> shrinkSteps;
    protected CustomShrinkStrategy _customShrink;

    public override void Init(ArenaShrinkSystem arenaShrinkSystem, IReadOnlyList<PenguinController> penguinNpcs, PenguinController pengunPlayer)
    {
        base.Init(arenaShrinkSystem, penguinNpcs, pengunPlayer);
        _customShrink = new CustomShrinkStrategy(shrinkSteps);
        shrink.SetStrategy(_customShrink);
    }

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        await shrink.ShrinkDown(token, _customShrink.GetTileShrinks());
    }
}