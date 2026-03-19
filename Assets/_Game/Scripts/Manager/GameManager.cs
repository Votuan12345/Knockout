using System.Collections;
using System.Collections.Generic;
using Game.Camera;
using UnityEngine;
using System;
using System.Diagnostics;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private bool enableLog = true;
    [SerializeField] private OutfitDatabaseSO outfitDatabase;
    [SerializeField] private ArrowSkinDatabaseSO arrowSkinDatabase;
    [SerializeField] private PenguinSkinDatabaseSO penguinSkinDatabase;
    [SerializeField] private VibrationManager vibrationManager;
    
    public event Action<int> OnCoinChanged;
    
    public MapId CurrentMapId { get; private set; } = MapId.ColorArena;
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
        PlayerData.EquippedSkin(id, type);
    }

    public void UnlockSkin(string id, SkinType type)
    {
        var dataRuntime = DataManager.Instance.GetRuntimeData(id, type);
        var dataSo = GetSkinSO(id, type);
        
        dataRuntime.AddAdsProgress(1,  dataSo);

        if (dataRuntime.IsUnlocked(dataSo))
        {
            PlayerData.EquippedSkin(id, type);
            DataManager.Instance.UpdateSkinDataUnlock(id, type);
        }
    }

    public void UnlockSkinDirect(string id, SkinType type)
    {
        var dataRuntime = DataManager.Instance.GetRuntimeData(id, type);
        var dataSo = GetSkinSO(id, type);

        if (!dataRuntime.IsUnlocked(dataSo))
        {
            dataRuntime.ForceUnlock(dataSo);
            DataManager.Instance.UpdateSkinDataUnlock(id, type);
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

    public void SpendMoney(int value)
    {
        PlayerData.SpendMoney(value);
        OnCoinChanged?.Invoke(value);
    }

    public void ClaimCoin(int value)
    {
        PlayerData.AddMoney(value);
        OnCoinChanged?.Invoke(value);
    }
}
