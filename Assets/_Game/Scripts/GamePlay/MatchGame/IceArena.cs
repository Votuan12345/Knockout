using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Game.Penguin;

public class IceArena : ArenaController
{
    [SerializeField] private float pullForce = 8f;

    private RingShrinkStrategy _ringShrink = new();

    public override void Init(ArenaShrinkSystem arenaShrinkSystem, IReadOnlyList<PenguinController> penguinNpcs, PenguinController pengunPlayer)
    {
        base.Init(arenaShrinkSystem, penguinNpcs, pengunPlayer);
        shrink.SetStrategy(_ringShrink);
    }
    
    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        if (turn >= 11)
        {
            await shrink.ShrinkDown(token, Grid.GetAllActiveTiles().ToList());
        }
        else await HandlePull(token);
    }

    private async UniTask HandlePull(CancellationToken token)
    {
        await shrink.ShrinkAnimated(_penguins, token);
    }
}