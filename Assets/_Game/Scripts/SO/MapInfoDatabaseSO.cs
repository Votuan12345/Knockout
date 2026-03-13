using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/Map/MapInfoDatabase")]
public class MapInfoDatabaseSO : ScriptableObject
{
    [SerializeField] private List<MapInfoSO> maps = new();

    private Dictionary<MapId, MapInfoSO> _map;

    private void OnEnable() => Build();

    private void Build()
    {
        _map = new Dictionary<MapId, MapInfoSO>();
        foreach (var info in maps)
        {
            if (info == null) continue;
            if (_map.ContainsKey(info.Id))
            {
                Debug.LogError($"Duplicate MapId: {info.Id}", info);
                continue;
            }
            _map[info.Id] = info;
        }
    }

    public IReadOnlyList<MapInfoSO> GetAll() => maps;
    public MapInfoSO GetById(MapId id)
    {
        if (_map == null) Build();
        _map.TryGetValue(id, out var info);
        return info;
    }
}