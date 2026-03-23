using System.Collections.Generic;
using UnityEngine;

public abstract class SkinDatabaseSO<T> : SkinDatabaseSOBase
    where T : SkinDataSO
{
    [SerializeField] protected SkinType skinType;
    [SerializeField] protected List<T> skins = new();
    
    protected Dictionary<string, T> _idMap;

    protected virtual void OnEnable() => Build();

    public virtual void Build()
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
    
    public virtual IReadOnlyList<T> GetAllTyped() => skins;
    
    public  virtual T GetByIdTyped(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (_idMap == null) Build();
        _idMap.TryGetValue(id, out var skin);
        return skin;
    }
    
    public override IReadOnlyList<SkinDataSO> GetAll()
        => skins as IReadOnlyList<SkinDataSO> ?? new List<SkinDataSO>(skins);
    
    public override SkinDataSO GetById(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (_idMap == null) Build();
        _idMap.TryGetValue(id, out var skin);
        return skin;
    }

    public override SkinDataSO GetFirst()
        => skins.Count > 0 ? skins[0] : null;

    public override SkinType GetSkinType()
    {
        return skinType;
    }
}