using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Game/Gacha/GachaTier")]
public class GachaTierSO : ScriptableObject
{
    [Header("Info")]
    public string TierName;
    [Range(1, 10)] public int TierNumber;
    public Sprite EggSprite;
    public Mesh EggMesh;
    public Material[] EggMaterials;
    public Sprite BgTier;
    public Vector3 LocalScale = new Vector3(1, 1, 1);
    public Vector3 LocalPosition = new Vector3(0, 0, 0);
    
    [Header("Cost")]
    public int CoinCost;
    public int AdsCost = 1;

    [Header("Items")]
    public List<GachaItemSO> Items = new();

    // =============================================
    // Roll
    // =============================================

    public GachaItemSO Roll()
    {
        if (Items == null || Items.Count == 0)
        {
            Debug.LogError($"[GachaTierSO] '{TierName}' không có item nào.");
            return null;
        }

        float total      = GetTotalWeight();
        float rand       = Random.Range(0f, total);
        float cumulative = 0f;

        foreach (var item in Items)
        {
            if (item == null) continue;
            cumulative += item.Weight;
            if (rand <= cumulative) return item;
        }

        return Items[Items.Count - 1];
    }

    public float GetTotalWeight()
    {
        float total = 0f;
        foreach (var item in Items)
            if (item != null) total += item.Weight;
        return total;
    }

    public float GetItemPercent(GachaItemSO item)
    {
        float total = GetTotalWeight();
        return total > 0f ? item.Weight / total * 100f : 0f;
    }

#if UNITY_EDITOR
    [Sirenix.OdinInspector.Button("Log Weights")]
    private void LogWeights()
    {
        float total = GetTotalWeight();
        foreach (var item in Items)
        {
            if (item == null) continue;
            Debug.Log($"  {item.SkinName}: {item.Weight} → {item.Weight / total * 100f:F1}%");
        }
    }
    
    [Sirenix.OdinInspector.Button("Auto Generate IDs")]
    private void AutoGenerateIds()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            var item = Items[i];
            if (item == null) continue;

            item.Id   = $"{TierName}_p_{i + 1}";
            item.name = $"GachaItem_{TierName}_{i + 1}_{item.SkinName}";
            item.SkinType = SkinType.PenguinSkin;
            
            string path    = UnityEditor.AssetDatabase.GetAssetPath(item);
            string renamed = UnityEditor.AssetDatabase.RenameAsset(path, item.name);

            if (!string.IsNullOrEmpty(renamed))
                Debug.LogWarning($"Rename failed: {renamed}");

            UnityEditor.EditorUtility.SetDirty(item);
        }
        
        string pathSO = UnityEditor.AssetDatabase.GetAssetPath(this);
        string renamedSO = UnityEditor.AssetDatabase.RenameAsset(pathSO, $"GachaTier_Tier{TierNumber}_{TierName}");
        
        if (!string.IsNullOrEmpty(renamedSO))
            Debug.LogWarning($"Rename failed: {renamedSO}");
        
        UnityEditor.EditorUtility.SetDirty(this);
        
        UnityEditor.AssetDatabase.SaveAssets();
        UnityEditor.AssetDatabase.Refresh();
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}