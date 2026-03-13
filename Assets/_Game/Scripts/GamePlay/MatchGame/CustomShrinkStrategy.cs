using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShrinkStep
{
    public List<Vector2Int> TilePositions = new(); // Custom GridPos
}

// Shrink Custom
public class CustomShrinkStrategy : IShrinkStrategy
{
    private readonly List<ShrinkStep> _steps;
    private int _currentStep = 0;
    private readonly List<ArenaTile> _result = new();

    public CustomShrinkStrategy(List<ShrinkStep> steps)
    {
        _steps = steps;
    }

    public IReadOnlyList<ArenaTile> GetTileShrinks()
    {
        return _result;
    }

    public IReadOnlyList<ArenaTile> GetNextTiles(ArenaTileGrid grid)
    {
        _result.Clear();
        if (_currentStep >= _steps.Count) return _result;

        var step = _steps[_currentStep++];
        foreach (var pos in step.TilePositions)
        {
            var tile = grid.GetTile(pos);
            if (tile != null && tile.IsActive)
                _result.Add(tile);
        }

        return _result;
    }

    public bool IsFinished(ArenaTileGrid grid)
        => _currentStep >= _steps.Count;

    public void Reset() => _currentStep = 0;
}