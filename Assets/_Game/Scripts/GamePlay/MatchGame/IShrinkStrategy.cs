using System.Collections.Generic;

public interface IShrinkStrategy
{
    IReadOnlyList<ArenaTile> GetTileShrinks();
    // List tile shrink
    IReadOnlyList<ArenaTile> GetNextTiles(ArenaTileGrid grid);

    bool IsFinished(ArenaTileGrid grid);
}