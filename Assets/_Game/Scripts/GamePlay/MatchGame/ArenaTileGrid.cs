using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

public class ArenaTileGrid : MonoBehaviour
{
    [SerializeField, ReadOnly] private int gridSizeX;
    [SerializeField, ReadOnly] private int gridSizeZ;
    [SerializeField] private float tileSize;
    [SerializeField] private Transform gridOrigin;
    [SerializeField] private Transform tileParent;

    private readonly Dictionary<Vector2Int, ArenaTile> _tileMap = new();
    private readonly List<ArenaTile> _ringCache = new();

    public Dictionary<Vector2Int, ArenaTile> GetTiles => _tileMap;
    public float TileSize => tileSize;
    // =============================================
    // Init
    // =============================================

    private void Awake()
    {
        var tiles = tileParent.GetComponentsInChildren<ArenaTile>();
        foreach (var tile in tiles)
            _tileMap[tile.GridPos] = tile;
    }

    // =============================================
    // Query
    // =============================================

    public ArenaTile GetTile(int x, int z) => GetTile(new Vector2Int(x, z));

    public ArenaTile GetTile(Vector2Int pos)
    {
        _tileMap.TryGetValue(pos, out var tile);
        return tile;
    }

    public bool IsTileActive(int x, int z) => IsTileActive(new Vector2Int(x, z));

    public bool IsTileActive(Vector2Int pos)
    {
        var tile = GetTile(pos);
        return tile != null && tile.IsActive;
    }

    // =============================================
    // Ring — shrink system
    // =============================================

    public List<ArenaTile> GetRingTiles(int ring)
    {
        _ringCache.Clear();

        int maxX = gridSizeX - ring - 1;
        int maxZ = gridSizeZ - ring - 1;

        if (ring > maxX || ring > maxZ) return _ringCache;

        for (int x = ring; x <= maxX; x++)
        {
            TryAddActive(x, ring);
            if (ring != maxZ) TryAddActive(x, maxZ);
        }

        for (int z = ring + 1; z < maxZ; z++)
        {
            TryAddActive(ring, z);
            if (ring != maxX) TryAddActive(maxX, z);
        }

        return _ringCache;
    }

    private void TryAddActive(int x, int z)
    {
        var tile = GetTile(x, z);
        if (tile != null && tile.IsActive)
            _ringCache.Add(tile);
    }

    // =============================================
    // Coordinate conversion
    // =============================================

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 local = worldPos - gridOrigin.position;
        return new Vector2Int(
            Mathf.RoundToInt(local.x / tileSize),
            Mathf.RoundToInt(local.z / tileSize)
        );
    }

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        return gridOrigin.position + new Vector3(
            gridPos.x * tileSize,
            0f,
            gridPos.y * tileSize
        );
    }

    public (int minX, int maxX, int minZ, int maxZ) GetBoundsAfterShrink(int ring)
    {
        return (ring, gridSizeX - ring - 1, ring, gridSizeZ - ring - 1);
    }
    
    public Vector3 GetGridCenter()
    {
        Vector3 min = GridToWorld(new Vector2Int(0, 0));
        Vector3 max = GridToWorld(new Vector2Int(gridSizeX - 1, gridSizeZ - 1));
        return (min + max) * 0.5f;
    }
    
    public IEnumerable<ArenaTile> GetAllActiveTiles()
        => _tileMap.Values.Where(t => t.IsActive);
    
    public int GetActiveTileCount()
        => _tileMap.Values.Count(t => t.IsActive);
    
    // =============================================
    // Editor helper
    // =============================================

#if UNITY_EDITOR
    [Button("Auto Assign Grid Positions")]
    private void AutoAssignGridPositions()
    {
        if (gridOrigin == null || tileSize <= 0f)
        {
            Debug.LogError("You need to set gridOrigin and tileSize first.");
            return;
        }

        var tiles = tileParent.GetComponentsInChildren<ArenaTile>();
        int assigned = 0;

        foreach (var tile in tiles)
        {
            // Calculate GridPos based on the actual world position of the tile
            // → Independent of the order of GetComponentsInChildren
            Vector3 local = tile.transform.position - gridOrigin.position;
            int x = Mathf.RoundToInt(local.x / tileSize);
            int z = Mathf.RoundToInt(local.z / tileSize);

            tile.GridPos = new Vector2Int(x, z);
            tile.gameObject.name = $"Tile ({x},{z})";

            UnityEditor.EditorUtility.SetDirty(tile);
            assigned++;
        }

        // Automatically update gridSize based on actual bounds
        gridSizeX = 0;
        gridSizeZ = 0;
        foreach (var tile in tiles)
        {
            if (tile.GridPos.x + 1 > gridSizeX) gridSizeX = tile.GridPos.x + 1;
            if (tile.GridPos.y + 1 > gridSizeZ) gridSizeZ = tile.GridPos.y + 1;
        }

        Debug.Log($"Assigned {assigned} tiles. Grid size: {gridSizeX}x{gridSizeZ}");
    }

    [Header("Spawn Settings")]
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private int spawnGridX;
    [SerializeField] private int spawnGridZ;

    [Button("Spawn Tiles")]
    private void SpawnTiles()
    {
        if (gridOrigin == null || tileSize <= 0f)
        {
            Debug.LogError("You need to set gridOrigin and tileSize first.");
            return;
        }

        if (tilePrefab == null)
        {
            Debug.LogError("You need to set tilePrefab first.");
            return;
        }

        // Xoá tile cũ trong tileParent trước khi spawn mới
        for (int i = tileParent.childCount - 1; i >= 0; i--)
        {
            if(tileParent.GetChild(i) == gridOrigin) continue;
            DestroyImmediate(tileParent.GetChild(i).gameObject);
        }

        for (int x = 0; x < spawnGridX; x++)
        {
            for (int z = 0; z < spawnGridZ; z++)
            {
                Vector3 worldPos = gridOrigin.position + new Vector3(
                    x * tileSize,
                    0f,
                    z * tileSize
                );

                var tile = (GameObject)UnityEditor.PrefabUtility
                    .InstantiatePrefab(tilePrefab, tileParent);

                tile.transform.position = worldPos;
                tile.name = $"Tile ({x},{z})";

                var arenaTile = tile.GetComponent<ArenaTile>();
                if (arenaTile != null)
                {
                    arenaTile.GridPos = new Vector2Int(x, z);
                    UnityEditor.EditorUtility.SetDirty(arenaTile);
                }
            }
        }

        // Cập nhật gridSize luôn sau khi spawn
        gridSizeX = spawnGridX;
        gridSizeZ = spawnGridZ;

        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"Spawned {spawnGridX * spawnGridZ} tiles. Grid size: {gridSizeX}x{gridSizeZ}");
    }
#endif
}