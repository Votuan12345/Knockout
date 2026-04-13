using System;
using System.Collections.Generic;

[Serializable]
public class GachaAdsProgress
{
    public List<GachaTierAdsData> tiers = new();

    public GachaTierAdsData GetOrCreate(string tierId)
    {
        var data = tiers.Find(x => x.TierId == tierId);
        if (data != null) return data;

        data = new GachaTierAdsData(tierId);
        tiers.Add(data);
        return data;
    }

    public int GetAdsWatched(string tierId)
        => GetOrCreate(tierId).AdsWatched;

    public bool GetHasUsedFirstFreeGacha(string tierId)
        => GetOrCreate(tierId).HasUsedFirstFreeGacha;
    
    public void AddAds(string tierId, int value, int adsCost)
    {
        var data = GetOrCreate(tierId);
        data.SetAdsWatched(Math.Min(data.AdsWatched + value, adsCost));
    }

    public bool IsReadyToRoll(string tierId, int adsCost)
        => GetOrCreate(tierId).AdsWatched >= adsCost;

    public void ConsumeRoll(string tierId)
        => GetOrCreate(tierId).SetAdsWatched(0);
    
    public void UseFirstFreeGacha(string tierId)
        => GetOrCreate(tierId).UseFirstFreeGacha();
}