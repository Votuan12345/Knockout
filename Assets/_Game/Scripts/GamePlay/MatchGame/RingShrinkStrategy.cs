using System.Collections.Generic;

// Ring Shirnk Bounds
public class RingShrinkStrategy : IShrinkStrategy
{
    private int _currentRing = 0;

    public int CurrentRing => _currentRing;

    public IReadOnlyList<ArenaTile> GetTileShrinks()
    {
        return null;
    }

    public IReadOnlyList<ArenaTile> GetNextTiles(ArenaTileGrid grid)
    {
        var tiles = grid.GetRingTiles(_currentRing);
        _currentRing++;
        return tiles;
    }

    public bool IsFinished(ArenaTileGrid grid)
    {
        var (minX, maxX, minZ, maxZ) = grid.GetBoundsAfterShrink(_currentRing);
        return minX >= maxX || minZ >= maxZ;
    }

    public void Reset() => _currentRing = 0;
}