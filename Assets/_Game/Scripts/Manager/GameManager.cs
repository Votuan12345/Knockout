using System.Collections;
using System.Collections.Generic;
using Game.Camera;
using UnityEngine;
using System;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private bool enableLog = true;
    [SerializeField] private OutfitDatabaseSO outfitDatabase;
    [SerializeField] private ArrowSkinDatabaseSO arrowSkinDatabase;
    [SerializeField] private PenguinSkinDatabaseSO penguinSkinDatabase;
    [SerializeField] private VibrationManager vibrationManager;
    
    public MapId CurrentMapId { get; private set; } = MapId.SnowIsland;
    public PlayerData PlayerData { get; private set; }
    public VibrationManager VibrationManager => vibrationManager;
    
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        
        GameLogger.EnableLogging = enableLog;
    }

    private void Start()
    {
        PlayerData = DataManager.Instance.PlayerData;
    }

    public void EquipSkin(string id, SkinType type)
    {
        switch (type)
        {
            case SkinType.ArrowSkin:
                PlayerData.SetEquippedArrowSkinId(id);
                break;
            case SkinType.CharacterSkin:
                PlayerData.SetEquippedOutfitId(id);
                break;
            case SkinType.PenguinSkin:
                PlayerData.SetEquippedPenguinSkinId(id);
                break;
        }
    }

    public void UnlockSkin(string id, SkinType type)
    {
        switch (type)
        {
            case SkinType.ArrowSkin:
                var arrowSkin = DataManager.Instance.GetArrowSkin(id);
                var arrowConfig = arrowSkinDatabase.GetById(arrowSkin.Id);

                arrowSkin.AddAdsProgress(1, arrowConfig);
                if (arrowSkin.IsUnlocked(arrowConfig))
                {
                    PlayerData.SetEquippedArrowSkinId(id);
                }
                break;
            case SkinType.CharacterSkin:
                var outfit = DataManager.Instance.GetOutfit(id);
                var outfitConfig = outfitDatabase.GetById(outfit.Id);
                
                outfit.AddAdsProgress(1, outfitConfig);
                if (outfit.IsUnlocked(outfitConfig))
                {
                    PlayerData.SetEquippedOutfitId(id);
                }
                
                break;
            case SkinType.PenguinSkin:
                var penguinSkin = DataManager.Instance.GetPenguinSkin(id);
                var penguinConfig = penguinSkinDatabase.GetById(penguinSkin.Id);
                
                penguinSkin.AddAdsProgress(1, penguinConfig);
                if (penguinSkin.IsUnlocked(penguinConfig))
                {
                    PlayerData.SetEquippedPenguinSkinId(id);
                }
                break;
        }
    }

    public void UnlockSkinDirect(string id, SkinType type)
    {
        switch (type)
        {
            case SkinType.CharacterSkin:
                var outfit = DataManager.Instance.GetOutfit(id);
                var outfitSO = outfitDatabase.GetById(id);
                if (!outfit.IsUnlocked(outfitSO))
                    outfit.ForceUnlock(); 
                break;
            case SkinType.ArrowSkin:
                var arrow = DataManager.Instance.GetArrowSkin(id);
                var arrowSO = arrowSkinDatabase.GetById(id);
                if (!arrow.IsUnlocked(arrowSO))
                    arrow.ForceUnlock();
                break;
            case SkinType.PenguinSkin:
                var penguin = DataManager.Instance.GetPenguinSkin(id);
                var penguinSO = penguinSkinDatabase.GetById(id);
                if (!penguin.IsUnlocked(penguinSO))
                    penguin.ForceUnlock();
                break;
        }
    }
    
    public void SetMapId(MapId mapId)
    {
        CurrentMapId = mapId;
    }
    

    public SkinDataSO GetSkinSO(string id, SkinType type)
    {
        return type switch
        {
            SkinType.CharacterSkin => outfitDatabase.GetById(id),
            SkinType.ArrowSkin     => arrowSkinDatabase.GetById(id),
            SkinType.PenguinSkin   => penguinSkinDatabase.GetById(id),
            _                      => null
        };
    }
}
