// =============================================
// ArenaShrinkSystem.cs
// =============================================
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class ArenaShrinkSystem : MonoBehaviour
{
    [SerializeField] private ArenaTileGrid grid;

    private int _currentRing = 0;
    private List<ArenaTile> _warningTiles = new();

    public int CurrentRing => _currentRing;

    public void WarningNextRing()
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        _warningTiles.AddRange(grid.GetRingTiles(_currentRing));
        foreach (var t in _warningTiles) t.ShowWarning();
    }

    public async UniTask Shrink(CancellationToken token)
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        var tiles = grid.GetRingTiles(_currentRing);
        foreach (var tile in tiles)
            tile.Deactivate();

        _currentRing++;

        await UniTask.Yield(token);
    }
    
    public (int minX, int maxX, int minZ, int maxZ) GetCurrentBounds(int gridX, int gridZ)
    {
        return (_currentRing, gridX - _currentRing - 1,
            _currentRing, gridZ - _currentRing - 1);
    }
}