using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class VolcanoArena : RandomArena
{
    // Turn 1: warning | Turn 2: shrink | Turn 3: warning | Turn 4: shrink...
    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        if (turn >= 11)
        {
            await shrink.ShrinkDown(token, Grid.GetAllActiveTiles().ToList());
        }
        else
        {
            bool isWarningTurn = turn % 2 == 1;
        
            if (isWarningTurn)
                shrink.WarningNextRing(_randomShrink.GetNextTiles(Grid));
            else
                await shrink.ShrinkDown(token, _randomShrink.GetTileShrinks());
        }
    }
}