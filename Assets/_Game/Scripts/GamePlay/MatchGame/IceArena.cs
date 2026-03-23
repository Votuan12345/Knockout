using Cysharp.Threading.Tasks;
using System.Threading;

public class IceArena : ArenaController
{
    private readonly RingShrinkStrategy _strategy = new();

    public override void Init(
        ArenaShrinkSystem shrinkSystem,
        System.Collections.Generic.IReadOnlyList<Game.Penguin.PenguinController> npcs,
        Game.Penguin.PenguinController player)
    {
        base.Init(shrinkSystem, npcs, player);
        _shrink.Init(platformGroup, _strategy);
    }

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        // if (turn % 2 == 1)
        //     _shrink.WarningNextGroup();
        // else
        // await _shrink.ShrinkNext(_penguins, token);
        
        await _shrink.ShrinkNext(_penguins, token);
    }
}