using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class SkinRuntimeData
{
    [SerializeField, ReadOnly] private string id;
    [SerializeField] private int currentAdsWatched;

    public string Id => id;
    public int CurrentAdsWatched => currentAdsWatched;

    public SkinRuntimeData(string id)
    {
        this.id = id;
        currentAdsWatched = 0;
    }

    public bool IsUnlocked(SkinDataSO config)
    {
        if (config == null) return false;
        if (_isForceUnlocked) return true;
        if (config.IsFree) return true;
        return currentAdsWatched >= config.AdsToUnlock;
    }

    public void AddAdsProgress(int value, SkinDataSO config)
    {
        currentAdsWatched += value;

        if (config != null)
            currentAdsWatched = Mathf.Clamp(currentAdsWatched, 0, config.AdsToUnlock);
    }
    
    public void ForceUnlock()
    {
        _isForceUnlocked = true;
    }

    private bool _isForceUnlocked = false;
}