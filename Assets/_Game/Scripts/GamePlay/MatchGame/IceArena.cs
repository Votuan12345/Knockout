using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using System.Collections.Generic;
using Game.Penguin;

public class IceArena : ArenaController
{
    public enum IceMode { PullNoWarning, ShrinkWithWarning }

    [SerializeField] private ArenaShrinkSystem shrink;
    [SerializeField] private IceMode mode;
    [SerializeField] private int gridSizeX;
    [SerializeField] private int gridSizeZ;
    
    private readonly List<PenguinController> _penguins = new();

    public void RegisterPenguin(PenguinController p) => _penguins.Add(p);
    public void UnregisterPenguin(PenguinController p) => _penguins.Remove(p);

    public override async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        if (mode == IceMode.PullNoWarning)
            await HandlePull(token);
        else
            await HandleWarning(turn, token);
    }

    // -----------------------------------------------
    // Mode 1: Pull — no warning, drag the penguin into a square.
    // -----------------------------------------------
    private async UniTask HandlePull(CancellationToken token)
    {
        await shrink.Shrink(token);

        var (minX, maxX, minZ, maxZ) = shrink.GetCurrentBounds(gridSizeX, gridSizeZ);

        foreach (var penguin in _penguins)
        {
            if (penguin == null) continue;

            Vector3 pos = penguin.transform.position;
            
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.z = Mathf.Clamp(pos.z, minZ, maxZ);

            penguin.transform.position = pos;
        }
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