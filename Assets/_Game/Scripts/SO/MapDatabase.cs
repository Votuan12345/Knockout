using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Map Database")]
public class MapDatabase : ScriptableObject
{
    public List<ArenaController> maps;

    public ArenaController GetMap(MapId id)
    {
        if(maps == null) return null;
        
        foreach (var map in maps)
        {
            if (map.mapId == id)
                return map;
        }

        return null;
    }
}