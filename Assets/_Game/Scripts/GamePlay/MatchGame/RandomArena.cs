using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;

public class RandomArena : ArenaController
{
    protected RandomShrinkStrategy _randomShrink = new(tilesPerTurn: 3);

    public override void Init(ArenaShrinkSystem arenaShrinkSystem, IReadOnlyList<PenguinController> penguinNpcs, PenguinController pengunPlayer)
    {
        base.Init(arenaShrinkSystem, penguinNpcs, pengunPlayer);
        shrink.SetStrategy(_randomShrink);
    }

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        await shrink.ShrinkDown(token,  _randomShrink.GetTileShrinks());
    }
}