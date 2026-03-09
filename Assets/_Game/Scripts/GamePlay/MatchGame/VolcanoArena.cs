using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class VolcanoArena : ArenaController
{
    [SerializeField] private ArenaShrinkSystem shrink;

    // Turn 1: warning | Turn 2: shrink | Turn 3: warning | Turn 4: shrink...
    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        bool isWarningTurn = turn % 2 == 1;
        
        if (isWarningTurn)
            shrink.WarningNextRing();
        else
            await shrink.Shrink(token);
    }
}