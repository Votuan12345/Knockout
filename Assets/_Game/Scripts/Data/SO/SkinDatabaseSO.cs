using System.Collections.Generic;
using UnityEngine;

public abstract class SkinDatabaseSO<T> : ScriptableObject, ISkinDatabase
    where T : SkinDataSO
{
    [SerializeField] private List<T> skins = new();

    private Dictionary<string, T> _idMap;

    private void OnEnable() => Build();

    public void Build()
    {
        _idMap = new Dictionary<string, T>();

        foreach (var skin in skins)
        {
            if (skin == null) continue;

            if (string.IsNullOrEmpty(skin.Id))
            {
                Debug.LogError($"[{GetType().Name}] Skin ID is null or empty", skin);
                continue;
            }

            if (_idMap.ContainsKey(skin.Id))
            {
                Debug.LogError($"[{GetType().Name}] Duplicate Skin ID: {skin.Id}", skin);
                continue;
            }

            _idMap.Add(skin.Id, skin);
        }
    }

    public T GetById(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (_idMap == null) Build();

        _idMap.TryGetValue(id, out var skin);
        return skin;
    }
    
    public T GetFirst() => skins.Count > 0 ? skins[0] : null;
    
    public IReadOnlyList<T> GetAll() => skins;
    
    IReadOnlyList<SkinDataSO> ISkinDatabase.GetAll() => skins as IReadOnlyList<SkinDataSO>
                                                        ?? new List<SkinDataSO>(skins);
}