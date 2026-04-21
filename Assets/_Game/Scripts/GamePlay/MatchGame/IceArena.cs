using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class IceArena : ArenaController
{
    [Header("Ice Shrink Config")]
    [SerializeField] private float scaleReducePerTurn = 1f;
    [SerializeField] private float minScale           = 0.1f;

    private ScaleShrinkStrategy _strategy;

    public override void Init(
        MatchGameController matchGameController,
        ArenaShrinkSystem shrinkSystem,
        System.Collections.Generic.IReadOnlyList<Game.Penguin.PenguinController> npcs,
        Game.Penguin.PenguinController player)
    {
        base.Init(matchGameController, shrinkSystem, npcs, player);

        _strategy = new ScaleShrinkStrategy(scaleReducePerTurn, minScale);
        _shrink.Init(platformGroup, _strategy);
    }

    protected override async UniTask HandleTurnEnd(int turn, CancellationToken token)
    {
        await _shrink.ShrinkNext(_penguins, token);
    }

    public override bool CheckShinkMap(int turn)
    {
        return true;
    }
}