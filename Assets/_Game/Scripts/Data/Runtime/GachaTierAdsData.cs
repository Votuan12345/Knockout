using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class GachaTierAdsData
{
    [SerializeField][ReadOnly] private string tierId;
    [SerializeField] private int adsWatched;
    [SerializeField] bool hasUsedFirstFreeGacha;
    
    public string TierId => tierId;
    public int AdsWatched => adsWatched;
    public  bool HasUsedFirstFreeGacha => hasUsedFirstFreeGacha;
    
    public GachaTierAdsData(string tierId)
    {
        this.tierId = tierId;
        this.adsWatched = 0;
        this.hasUsedFirstFreeGacha = false;
    }

    public void SetAdsWatched(int adsWatched)
    {
        this.adsWatched = adsWatched;
    }
    
    public void UseFirstFreeGacha()
    {
        hasUsedFirstFreeGacha = true;
    }
}