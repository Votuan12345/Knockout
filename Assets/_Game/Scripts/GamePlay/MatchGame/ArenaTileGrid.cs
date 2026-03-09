using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class ArenaTileGrid : MonoBehaviour
{
    [SerializeField] private ArenaTile[] tilesFlat;
    [SerializeField] private int gridSizeX;
    [SerializeField] private int gridSizeZ;
    [SerializeField] private float tileSize;
    [SerializeField] private Transform gridOrigin;

    private readonly List<ArenaTile> _ringCache = new();
    private ArenaTile[,] _grid;

    private void Start()
    {
        _grid = new ArenaTile[gridSizeX, gridSizeZ];


        for (int i = 0; i < gridSizeX; i++)
        {
            for (int j = 0; j < gridSizeZ; j++)
            {
                _grid[i, j] = null;
            }
        }

        foreach (var tile in tilesFlat)
        {
            _grid[tile.TilePos.x, tile.TilePos.y] = tile;
        }
    }

    public List<ArenaTile> GetRingTiles(int ring)
    {
        _ringCache.Clear();

        int maxX = gridSizeX - ring - 1;
        int maxZ = gridSizeZ - ring - 1;

        if (ring > maxX || ring > maxZ) return _ringCache;

        // Top & Bottom row
        for (int x = ring; x <= maxX; x++)
        {
            AddIfActive(GetTile(x, ring));
            if (ring != maxZ)
                AddIfActive(GetTile(x, maxZ));
        }

        // Left & Right column
        for (int z = ring + 1; z < maxZ; z++)
        {
            AddIfActive(GetTile(ring, z));
            if (ring != maxX)
                AddIfActive(GetTile(maxX, z));
        }

        return _ringCache;
    }

    private void AddIfActive(ArenaTile tile)
    {
        if (tile != null && tile.IsActive)
            _ringCache.Add(tile);
    }

    public ArenaTile GetTile(int x, int z)
    {
        if (x < 0 || x >= gridSizeX) return null;
        if (z < 0 || z >= gridSizeZ) return null;

        return _grid[x, z];
    }

    public bool IsTileActive(int x, int z)
    {
        var tile = GetTile(x, z);
        return tile != null && tile.IsActive;
    }

    [Button("World To Grid")]
    public Vector2Int WorldToGrid(Vector3 position)
    {
        Vector3 local = position - gridOrigin.position;

        int x = Mathf.RoundToInt(local.x / tileSize);
        int z = Mathf.RoundToInt(local.z / tileSize);

        return new Vector2Int(x, z);
    }

    [Button("find ref")]
    private void FindRef()
    {
        tilesFlat = FindObjectsOfType<ArenaTile>();
        tileSize = gridOrigin.GetComponent<Collider>().bounds.size.x;

        int k = 0;
        for (int i = 0; i < gridSizeX; i++)
        {
            for (int j = 0; j < gridSizeZ; j++)
            {
                if (tilesFlat[k] != null)
                {
                    tilesFlat[k].TilePos = new Vector2Int(i, j);
                    tilesFlat[k].gameObject.name = $"Tile {i}-{j}";
                }

                k++;
            }
        }
    }
}