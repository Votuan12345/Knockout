using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using System.Collections.Generic;
using Game.Penguin;

public class IceArena : ArenaController
{
    public enum IceMode { PullNoWarning, ShrinkWithWarning }

    [SerializeField] private IceMode mode;
    [SerializeField] private int gridSizeX;
    [SerializeField] private int gridSizeZ;
    [SerializeField] private float pullForce = 8f;

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        if (mode == IceMode.PullNoWarning)
            await HandlePull(token);
        else
            await HandleWarning(turn, token);
    }

    // -----------------------------------------------
    // Mode 1: Pull — animate co + đẩy penguin dần
    // -----------------------------------------------
    private async UniTask HandlePull(CancellationToken token)
    {
        await shrink.ShrinkAnimated(_penguins, token);
    }

    // -----------------------------------------------
    // Mode 2: Warning — Previous turn warning
    // -----------------------------------------------
    private bool _warningShown;

    private async UniTask HandleWarning(int turn, CancellationToken token)
    {
        if (!_warningShown)
        {
            shrink.WarningNextRing();
            _warningShown = true;
        }
        else
        {
            await shrink.Shrink(token);
            _warningShown = false;
        }

        await UniTask.Yield(token);
    }
}