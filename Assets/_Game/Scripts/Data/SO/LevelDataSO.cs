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

    [Header("Bot Behavior")]
    [HideIf(nameof(randomMap))]
    public int attackCount;
    [HideIf(nameof(randomMap))]
    public int randomCount;
    [HideIf(nameof(randomMap))]
    public int hideCount;
    
#if UNITY_EDITOR
    private void OnValidate()
    {
        int botTotal = attackCount + randomCount + hideCount;
        int expectedBots = playerCount - 1; 

        if (botTotal != expectedBots && !randomMap)
        {
            Debug.LogWarning(
                $"[{name}] attackCount + randomCount + hideCount = {botTotal} " +
                $"nhưng playerCount - 1 = {expectedBots}. Kiểm tra lại!");
        }
    }
#endif
}
