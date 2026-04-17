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
    [SerializeField] private bool isTutorial;
    //[SerializeField] private int currentLevel;
    
    [SerializeField] private string equippedOutfitId;
    [SerializeField] private string equippedPenguinSkinId;
    [SerializeField] private string equippedArrowSkinId;
    [SerializeField] private BoosterRuntimeData boosterData;
    
    public bool IsSoundOn { get => isSoundOn; set => isSoundOn = value; }
    public bool IsMusicOn { get => isMusicOn; set => isMusicOn = value; }
    public bool IsVibrateOn { get => isVibrateOn; set => isVibrateOn = value; }
    public int Money => money;
    public bool IsTutorial { get => isTutorial; set => isTutorial = value; }
    //public int CurrentLevel => Mathf.Max(currentLevel, 1);
    public BoosterRuntimeData BoosterData => boosterData;
    
    public PlayerData()
    {
        money = 30;
        isMusicOn = true;
        isSoundOn = true;
        isVibrateOn = true;
        equippedOutfitId = "";
        equippedArrowSkinId = "";
        equippedPenguinSkinId = "";
        isTutorial = false;
        //currentLevel = 1;
        boosterData = new BoosterRuntimeData();
    }
    
    public void SetMoney(int value)
    {
        money = Mathf.Max(0, value);
    }
    
    public bool HasSkin(SkinType skinType)
    {
        return skinType switch
        {
            SkinType.PenguinSkin => !string.IsNullOrEmpty(equippedPenguinSkinId),
            SkinType.CharacterSkin => !string.IsNullOrEmpty(equippedOutfitId),
            SkinType.ArrowSkin => !string.IsNullOrEmpty(equippedArrowSkinId),
            _ => false
        };
    }
    
    public bool IsEquipped(string id, SkinType type)
    {
        return type switch
        {
            SkinType.CharacterSkin => equippedOutfitId.Equals(id),
            SkinType.ArrowSkin     => equippedArrowSkinId.Equals(id),
            SkinType.PenguinSkin   => equippedPenguinSkinId.Equals(id),
            _                      => false
        };
    }
    
    public void EquippedSkin(string id, SkinType type)
    {
        switch (type)
        {
            case SkinType.ArrowSkin:
                equippedArrowSkinId = id;
                break;
            case SkinType.PenguinSkin:
                equippedPenguinSkinId = id;
                break;
            case SkinType.CharacterSkin:
                equippedOutfitId = id;
                break;
        }
    }

    public string GetEquippedSkinId(SkinType skinType)
    {
        return skinType switch
        {
            SkinType.CharacterSkin => equippedOutfitId,
            SkinType.ArrowSkin => equippedArrowSkinId,
            SkinType.PenguinSkin => equippedPenguinSkinId,
            _ => string.Empty
        };
    }
    
    public void AddMoney(int value)
    {
        money = Mathf.Clamp(money + value, 0, int.MaxValue);
    }

    public void SpendMoney(int value)
    {
        money = Mathf.Clamp(money - value, 0, int.MaxValue);
    }

    // public void NextLevel()
    // {
    //     // set current level to at least 1 before incrementing
    //     currentLevel = Mathf.Max(currentLevel, 1);
    //     currentLevel++;
    // }
}

