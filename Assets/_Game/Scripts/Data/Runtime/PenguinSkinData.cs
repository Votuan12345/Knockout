using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class PenguinSkinData
{
    [SerializeField, ReadOnly] private string id;
    [SerializeField] private int currentAdsWatched;

    // =======================
    // Getter
    // =======================

    public string Id => id;
    public int CurrentAdsWatched => currentAdsWatched;

    // =======================
    // Constructor
    // =======================

    public PenguinSkinData(string id)
    {
        this.id = id;
        currentAdsWatched = 0;
    }

    public PenguinSkinData(string id, int currentAdsWatched)
    {
        this.id = id;
        this.currentAdsWatched = currentAdsWatched;
    }

    // =======================
    // Logic
    // =======================

    public bool IsUnlocked(OutfitDataSO config)
    {
        if (config == null)
            return false;

        if (config.IsFree)
            return true;

        return currentAdsWatched >= config.AdsToUnlock;
    }

    public void AddAdsProgress(int value, OutfitDataSO config)
    {
        currentAdsWatched += value;

        if (config != null)
        {
            currentAdsWatched = Mathf.Clamp(
                currentAdsWatched,
                0,
                config.AdsToUnlock
            );
        }
    }
}