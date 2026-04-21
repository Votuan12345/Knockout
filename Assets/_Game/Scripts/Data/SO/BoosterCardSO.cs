using Sirenix.OdinInspector;
using UnityEngine;

public enum BoosterRarity
{
    Common = 0,
    Rare   = 1,
    Epic   = 2
}

[CreateAssetMenu(menuName = "Game/Booster/Booster Card", fileName = "BoosterCard")]
public class BoosterCardSO : ScriptableObject
{
    [Header("Identity")]
    public string id;
    [TextArea(2, 4)]
    public string cardName;
    [TextArea(3, 6)]
    public string description;
    public Sprite icon;
    public Sprite iconWin;
    
    [Header("Config")]
    public int price;
    public int turnCount = 1;
    
    [Header("Effect")]
    public BoosterEffectSO effect;

    [Header("Unlock")]
    [ReadOnly] public int unlockAfterWins; 
}