using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Sirenix.OdinInspector;
using UnityEngine;
using Game.Penguin;

public class ArenaShrinkSystem : MonoBehaviour
{
    [ShowInInspector, ReadOnly] private ArenaTileGrid grid;

    [Header("Shrink Animation")]
    [SerializeField] private float shrinkDuration = 0.6f;
    
    [Header("Deactivate Animation")]
    [SerializeField] private float deactivateDuration = 0.6f;
    
    private int _currentRing = 0;
    private IShrinkStrategy _strategy;
    private readonly List<ArenaTile> _warningTiles = new();
    private readonly HashSet<PenguinController> pushedPenguins = new HashSet<PenguinController>();
    
    // _snapshot => Revive
    private int _snapshotRing = 0;
    private Dictionary<Vector2Int, TileSnapshot> _tileSnapshot = new();
    
    public int CurrentRing => _currentRing;

    public void Init(ArenaTileGrid grid)
    {
        this.grid = grid;
    }

    public void WarningNextRing(IReadOnlyList<ArenaTile> currentTiles)
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        var tiles = currentTiles;
        
        if(currentTiles == null || currentTiles.Count == 0) tiles = grid.GetRingTiles(_currentRing);
        
        _warningTiles.AddRange(tiles);
        foreach (var t in _warningTiles) t.ShowWarning();
    }
    
    public void SetStrategy(IShrinkStrategy strategy)
    {
        _strategy = strategy;
    }

    public async UniTask ShrinkDown(CancellationToken token, IReadOnlyList<ArenaTile> currentTiles)
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        // Use strategy 
        var tiles = currentTiles;
        
        if(currentTiles == null || currentTiles.Count == 0) tiles = grid.GetRingTiles(_currentRing);

        await UniTask.WhenAll(
            tiles.Select(tile => tile.DeactivateAnimated(deactivateDuration, token))
        );
    }
    
    public async UniTask Shrink(CancellationToken token)
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        var tiles = grid.GetRingTiles(_currentRing);
        foreach (var tile in tiles) tile.Deactivate();

        _currentRing++;
        await UniTask.Yield(token);
    }
    
    #region Shrink
    public async UniTask ShrinkAnimated(IReadOnlyList<PenguinController> penguins, CancellationToken token)
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        var tiles = grid.GetRingTiles(_currentRing);
        var (minX, maxX, minZ, maxZ) = grid.GetBoundsAfterShrink(_currentRing);

        pushedPenguins.Clear();
        
        var tasks = new UniTask[tiles.Count];
        
        for (int i = 0; i < tiles.Count; i++)
        {
            var tile = tiles[i];
            ShrinkEdge edge = GetEdge(tile.GridPos, minX, maxX, minZ, maxZ);
            tasks[i] = tile.ShrinkAndDeactivate(edge, shrinkDuration, grid.TileSize, grid, penguins ,pushedPenguins, token);
        }

        await UniTask.WhenAll(tasks);
        _currentRing++;
    }
    
    private static ShrinkEdge GetEdge(
        Vector2Int pos,
        int minX, int maxX,
        int minZ, int maxZ)
    {
        ShrinkEdge edge = ShrinkEdge.None;

        if (pos.x == minX) edge |= ShrinkEdge.Left;
        if (pos.x == maxX) edge |= ShrinkEdge.Right;
        if (pos.y == minZ) edge |= ShrinkEdge.Bottom;
        if (pos.y == maxZ) edge |= ShrinkEdge.Top;

        return edge;
    }

    #endregion
    
    public (int minX, int maxX, int minZ, int maxZ) GetCurrentBounds()
        => grid.GetBoundsAfterShrink(_currentRing);

    #region Snapping
    public void TakeSnapshot()
    {
        _snapshotRing = _currentRing;
        _tileSnapshot.Clear();

        foreach (var (pos, tile) in grid.GetTiles)
        {
            _tileSnapshot[pos] = new TileSnapshot
            {
                IsActive  = tile.IsActive,
                IsWarning = tile.IsWarning
            };
        }
    }
    
    public void RestoreSnapshot()
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        _currentRing = _snapshotRing;

        foreach (var (pos, snapshot) in _tileSnapshot)
        {
            var tile = grid.GetTile(pos);
            if (tile == null) continue;

            tile.RestoreFromSnapshot(snapshot);
            
            if (snapshot.IsWarning)
                _warningTiles.Add(tile);
        }
    }
    
    #endregion
    
    public void Restart()
    {
        foreach (var t in _warningTiles) t.ResetWarning();
        _warningTiles.Clear();

        _currentRing = 0;

        var allTiles = grid.GetTiles;
        foreach (var tile in allTiles)
            tile.Value.Restart();
    }
}