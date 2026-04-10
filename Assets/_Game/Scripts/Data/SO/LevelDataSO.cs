using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Data/Level", fileName = "Level Data")]
public class LevelDataSO : ScriptableObject
{
    [ReadOnly] public int level;
    public int playerCount;
    public Difficulty difficulty;

    [Header("Map")]
    public bool randomMap;

    [HideIf(nameof(randomMap))]
    public MapId fixedMapId;
}
