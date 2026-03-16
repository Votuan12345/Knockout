using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class PlayerData
{
    [SerializeField] private bool isSoundOn;
    [SerializeField] private bool isMusicOn;
    [SerializeField] private bool isVibrateOn;

    [SerializeField] private int money;

    [SerializeField] private string equippedOutfitId;
    [SerializeField] private string equippedPenguinSkinId;
    [SerializeField] private string equippedArrowSkinId;
    
    public bool IsSoundOn { get => isSoundOn; set => isSoundOn = value; }
    public bool IsMusicOn { get => isMusicOn; set => isMusicOn = value; }
    public bool IsVibrateOn { get => isVibrateOn; set => isVibrateOn = value; }
    public int Money => money;
    public string EquippedOutfitId => equippedOutfitId;
    public string EquippedPenguinSkinId => equippedPenguinSkinId;
    public string EquippedArrowSkinId => equippedArrowSkinId;
    
    public PlayerData()
    {
        money = 0;
        isMusicOn = true;
        isSoundOn = true;
        isVibrateOn = true;
        equippedOutfitId = "";
        equippedArrowSkinId = "";
        equippedPenguinSkinId = "";
    }
    
    public void SetMoney(int value)
    {
        money = Mathf.Max(0, value);
    }
    
    public bool HasOutfit()
    {
        return !string.IsNullOrEmpty(equippedOutfitId);
    }

    public void SetEquippedOutfitId(string equippedOutfitId)
    {
        this.equippedOutfitId = equippedOutfitId;
    }

    public bool HasPenguinSkin()
    {
        return !string.IsNullOrEmpty(equippedPenguinSkinId);
    }

    public void SetEquippedPenguinSkinId(string equippedPenguinSkinId)
    {
        this.equippedPenguinSkinId = equippedPenguinSkinId;
    }
    
    public bool HasArrowSkin()
    {
        return !string.IsNullOrEmpty(equippedArrowSkinId);
    }

    public void SetEquippedArrowSkinId(string equippedArrowSkinId)
    {
        this.equippedArrowSkinId = equippedArrowSkinId;
    }

    public void AddMoney(int value)
    {
        money = Mathf.Clamp(money + value, 0, int.MaxValue);
    }

    public void SpendMoney(int value)
    {
        money = Mathf.Clamp(money - value, 0, int.MaxValue);
    }
}

