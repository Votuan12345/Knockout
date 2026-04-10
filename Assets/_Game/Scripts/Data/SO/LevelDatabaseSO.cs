using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Data/Level DataBase", fileName = "LevelDatabase", order = 0)]
public class LevelDatabaseSO : ScriptableObject
{
    [SerializeField] private List<LevelDataSO> levels = new();

    private Dictionary<int, LevelDataSO> _levelMap;

    private void OnEnable() => Build();

    public void Build()
    {
        _levelMap = new Dictionary<int, LevelDataSO>();

        for (int i = 0; i < levels.Count; i++)
        {
            var data = levels[i];
            if (data == null) continue;
            
            data.level = i + 1;

            if (_levelMap.ContainsKey(data.level))
            {
                Debug.LogError($"[LevelDatabaseSO] Duplicate level: {data.level}", data);
                continue;
            }

            _levelMap.Add(data.level, data);
        }
    }

    public LevelDataSO GetLevel(int level)
    {
        if (_levelMap == null) Build();
        _levelMap.TryGetValue(level, out var data);
        return data;
    }

    public int TotalLevel => levels.Count;
    public IReadOnlyList<LevelDataSO> GetAll() => levels;

#if UNITY_EDITOR
    [Button("Validate Levels")]
    public void ValidateLevels()
    {
        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i] == null)
            {
                Debug.LogWarning($"[LevelDatabaseSO] Level slot {i + 1} is null");
                continue;
            }

            levels[i].level = i + 1;
            UnityEditor.EditorUtility.SetDirty(levels[i]);
        }

        UnityEditor.AssetDatabase.SaveAssets();
        Debug.Log("[LevelDatabaseSO] Validated all levels.");
    }

    [Button("Clear All Levels")]
    private void ClearLevels()
    {
        levels.Clear();
    }
#endif
}