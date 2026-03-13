using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

public class ColorArena : RandomArena
{
    // Turn 1: warning | Turn 2: shrink | Turn 3: warning | Turn 4: shrink...
    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        bool isWarningTurn = turn % 2 == 1;
        
        if (isWarningTurn)
            shrink.WarningNextRing();
        else
            await shrink.ShrinkDown(token);
    }
}