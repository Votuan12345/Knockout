using System.Collections.Generic;
using UnityEngine;

// Random Shrink
public class RandomShrinkStrategy : IShrinkStrategy
{
    private readonly int _tilesPerTurn;
    private readonly List<ArenaTile> _result = new();

    public RandomShrinkStrategy(int tilesPerTurn = 3)
    {
        _tilesPerTurn = tilesPerTurn;
    }

    public IReadOnlyList<ArenaTile> GetTileShrinks()
    {
        return _result;
    }

    public IReadOnlyList<ArenaTile> GetNextTiles(ArenaTileGrid grid)
    {
        _result.Clear();
        
        var activeTiles = new List<ArenaTile>();
        foreach (var tile in grid.GetAllActiveTiles())
            activeTiles.Add(tile);
        
        for (int i = activeTiles.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            (activeTiles[i], activeTiles[rand]) = (activeTiles[rand], activeTiles[i]);
        }

        int count = Mathf.Min(_tilesPerTurn, activeTiles.Count);
        for (int i = 0; i < count; i++)
            _result.Add(activeTiles[i]);

        return _result;
    }

    public bool IsFinished(ArenaTileGrid grid)
        => grid.GetActiveTileCount() <= 1;
}