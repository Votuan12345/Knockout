// =============================================
// VolcanoArena.cs — Map Hỏa
// =============================================
using Cysharp.Threading.Tasks;
using System.Threading;

public class VolcanoArena : ArenaController
{
    private readonly CustomShrinkStrategy _strategy = new();

    public override void Init(
        MatchGameController matchGameController,
        ArenaShrinkSystem shrinkSystem,
        System.Collections.Generic.IReadOnlyList<Game.Penguin.PenguinController> npcs,
        Game.Penguin.PenguinController player)
    {
        base.Init(matchGameController, shrinkSystem, npcs, player);
        _shrink.Init(platformGroup, _strategy);
    }

    public override bool CheckShinkMap(int turn)
    {
        return turn % 2 != 1;
    }

    protected override async UniTask HandleTurnEnd(int turn, CancellationToken token)
    {
        if (turn % 2 == 1)
            _shrink.WarningNextGroup();
        else
            await _shrink.ShrinkNext(_penguins, token);
    }
}
