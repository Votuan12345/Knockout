using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct PlayerOutFit
{
    public GameObject fitout;
    public OutfitDataSO outfitData;
}

public class PlayerOutFitManager : MonoBehaviour
{
    [SerializeField] private List<PlayerOutFit> playerOutFits = new List<PlayerOutFit>();
    
    private readonly Dictionary<string, PlayerOutFit> outfitMap = new Dictionary<string, PlayerOutFit>();
    private PlayerOutFit currentPlayerOutFit;

    public void Init()
    {
        foreach (PlayerOutFit p in playerOutFits)
        {
            if (outfitMap.ContainsKey(p.outfitData.Id)) continue;
            
            outfitMap[p.outfitData.Id] = p;
        }

        var outfitId = DataManager.Instance.PlayerData.EquippedOutfitId;
        if (outfitMap.ContainsKey(outfitId))
        {
            ChangeOutFit(outfitId);
        }
    }

    public void ChangeOutFit(string outfitId)
    {
        var outfitout = outfitMap[outfitId];
        
        if (currentPlayerOutFit.fitout == outfitout.fitout) return;

        foreach (var o in  playerOutFits)
        {
            if(outfitout.fitout == o.fitout) continue;
            
            if(o.fitout.activeSelf) o.fitout.SetActive(false);
        }
        
        if(outfitout.fitout != null) 
            outfitout.fitout.SetActive(true); 
        
        currentPlayerOutFit = outfitout;
    } 
}