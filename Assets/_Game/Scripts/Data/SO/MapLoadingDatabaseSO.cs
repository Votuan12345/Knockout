using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Loading/MapLoadingDatabase")]
public class MapLoadingDatabaseSO  : ScriptableObject
{
    [SerializeField] private List<MapLoadingSO> maps = new();
    private Dictionary<MapId, MapLoadingSO> _map;

    private void OnEnable() => Build();

    private void Build()
    {
        _map = new Dictionary<MapId, MapLoadingSO>();
        foreach (var m in maps)
        {
            if (m != null) _map[m.MapId] = m;
        }
    }

    public MapLoadingSO Get(MapId id)
    {
        if (_map == null) Build();
        _map.TryGetValue(id, out var config);
        return config;
    }
}