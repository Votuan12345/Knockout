using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Gacha/GachaTier")]
public class GachaTierSO : ScriptableObject
{
    [Header("Info")]
    public string TierName;
    public Sprite EggSprite;
    public Mesh EggMesh;
    public Material[] EggMaterials;
    public Sprite BgTier;
    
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
#endif
}