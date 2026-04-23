using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class DataManager : Singleton<DataManager>
{
    private static string _playerFilePath;
    private static string _outfitFilePath;
    private static string _penguinSkinFilePath;
    private static string _arrowSkinFilePath;
    private static string _gachaAdsFilePath;
    
    [Header("Configs")] 
    [SerializeField] private OutfitDatabaseSO outfitDatabaseSO;
    [SerializeField] private PenguinSkinDatabaseSO penguinSkinDatabaseSO;
    [SerializeField] private ArrowSkinDatabaseSO arrowSkinDatabaseSO;
    [SerializeField] private BoosterDatabaseSO boosterDatabaseSO;
    
    public PlayerData PlayerData { get; private set; }

    // Outfit
    public List<SkinRuntimeData> OutfitDatas { get; private set; } = new();
    public Dictionary<string, SkinRuntimeData> OutfitMap { get; private set; } = new();
    public HashSet<string> OutfitSkinUnlock { get; private set; } = new();

    // Penguin Skin
    public List<SkinRuntimeData> PenguinSkinDatas { get; private set; } = new();
    public Dictionary<string, SkinRuntimeData> PenguinSkinMap { get; private set; } = new();
    public HashSet<string> PenguinSkinUnlock { get; private set; } = new();
    
    // Arrow Skin
    public List<SkinRuntimeData> ArrowSkinDatas { get; private set; } = new();
    public Dictionary<string, SkinRuntimeData> ArrowSkinMap { get; private set; } = new();
    public HashSet<string> ArrowSkinUnlock { get; private set; } = new();
    
    // Gacha
    public GachaAdsProgress GachaAdsProgress { get; private set; }
    
    protected string BasePath => Application.persistentDataPath;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);

        _playerFilePath = Path.Combine(BasePath, "playerData.json");
        _outfitFilePath     = Path.Combine(BasePath, "outfits.json");
        _penguinSkinFilePath = Path.Combine(BasePath, "penguinSkins.json");
        _arrowSkinFilePath   = Path.Combine(BasePath, "arrowSkins.json");
        _gachaAdsFilePath = Path.Combine(BasePath, "gachaAds.json");
        
        Init();
    }

    private void Init()
    {
        LoadPlayerData();
        LoadSkinData(
            _outfitFilePath,
            outfitDatabaseSO,
            OutfitDatas,
            OutfitMap,
            OutfitSkinUnlock
        );
        
        LoadSkinData(
            _penguinSkinFilePath,
            penguinSkinDatabaseSO,
            PenguinSkinDatas,
            PenguinSkinMap,
            PenguinSkinUnlock
        );
        
        LoadSkinData(
            _arrowSkinFilePath,
            arrowSkinDatabaseSO,
            ArrowSkinDatas,
            ArrowSkinMap,
            ArrowSkinUnlock
        );
        
        LoadGachaAdsData();
        
        PlayerData.BoosterData.SyncDefault(boosterDatabaseSO);
        
        InitDefaultEquippedSkin(SkinType.CharacterSkin, outfitDatabaseSO);
        InitDefaultEquippedSkin(SkinType.ArrowSkin, arrowSkinDatabaseSO);
        InitDefaultEquippedSkin(SkinType.PenguinSkin, penguinSkinDatabaseSO);
    }

    #region Load Data

    private void LoadPlayerData()
    {
        PlayerData = JsonDataHandler.LoadBase64<PlayerData>(_playerFilePath) ?? new PlayerData();
    }

    private void LoadSkinData(
        string filePath,
        ISkinDatabase database,
        List<SkinRuntimeData> dataList,
        Dictionary<string, SkinRuntimeData> dataMap,
        HashSet<string> skinUnlockSet)
    {
        var wrapper = JsonDataHandler.LoadBase64<SkinRuntimeCollection>(filePath);

        var loaded = wrapper?.items ?? new List<SkinRuntimeData>();
        dataList.Clear();
        dataList.AddRange(loaded);

        dataMap.Clear();
        foreach (var data in dataList)
        {
            dataMap[data.Id] = data;
            if (skinUnlockSet != null)
            {
                var so = database.GetById(data.Id);
                if (data.IsUnlocked(so) && data.Id == so.Id)
                {
                    skinUnlockSet.Add(data.Id);
                }
            }
        }

        bool changed = ValidateSkinData(database, dataList, dataMap);
        if (changed)
            SaveSkinData(filePath, dataList);
    }
    
    private void LoadGachaAdsData()
    {
        GachaAdsProgress = JsonDataHandler.LoadBase64<GachaAdsProgress>(_gachaAdsFilePath) 
                           ?? new GachaAdsProgress();
    }
    
    #endregion

    #region Create / Validate Data
    private void InitDefaultEquippedSkin(SkinType type, ISkinDatabase database)
    {
        if (type != database.GetSkinType())
        {
            Debug.LogError("Type != DatabaseSO type");
        }
        if (PlayerData.HasSkin(type)) return;
    
        foreach (var so in database.GetAll())
        {
            if (!so.IsFree) continue;
            PlayerData.EquippedSkin(so.Id, type);
            return;
        }
    }
    
    private bool ValidateSkinData(
        ISkinDatabase database, 
        List<SkinRuntimeData> dataList,
        Dictionary<string, SkinRuntimeData> dataMap)
    {
        bool changed = false;

        foreach (var config in database.GetAll())
        {
            if (dataMap.ContainsKey(config.Id)) continue;

            var data = new SkinRuntimeData(config.Id);
            dataList.Add(data);
            dataMap[config.Id] = data;
            changed = true;
        }

        return changed;
    }

    #endregion

    #region Save Data

    public void SavePlayerData()    => JsonDataHandler.SaveBase64(PlayerData, _playerFilePath);
    public void SaveOutfitData()    => SaveSkinData(_outfitFilePath,      OutfitDatas);
    public void SavePenguinSkinData() => SaveSkinData(_penguinSkinFilePath, PenguinSkinDatas);
    public void SaveArrowSkinData()   => SaveSkinData(_arrowSkinFilePath,   ArrowSkinDatas);
    public void SaveGachaAdsData()  => JsonDataHandler.SaveBase64(GachaAdsProgress, _gachaAdsFilePath);
    
    private void SaveSkinData(string filePath, List<SkinRuntimeData> dataList)
    {
        var wrapper = new SkinRuntimeCollection(dataList);
        JsonDataHandler.SaveBase64(wrapper, filePath);
    }

    private void SaveAll()
    {
        SavePlayerData();
        SaveOutfitData();
        SavePenguinSkinData();
        SaveArrowSkinData();
        SaveGachaAdsData();
    }
    
    #endregion

    #region Auto Save

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            SaveAll();
        }
    }

    private void OnApplicationQuit()
    {
        SaveAll();
    }

    #endregion

    #region Helpers

    public SkinRuntimeData GetOutfit(string id)
    {
        OutfitMap.TryGetValue(id, out var data);
        return data;
    }

    public SkinRuntimeData GetPenguinSkin(string id)
    {
        PenguinSkinMap.TryGetValue(id, out var data);
        return data;
    }

    public SkinRuntimeData GetArrowSkin(string id)
    {
        ArrowSkinMap.TryGetValue(id, out var data);
        return data;
    }

    public void UpdateSkinDataUnlock(string id, SkinType type)
    {
        switch (type)
        {
            case SkinType.CharacterSkin:
                OutfitSkinUnlock.Add(id);
                break;
            case SkinType.PenguinSkin:
                PenguinSkinUnlock.Add(id);
                break;
            case SkinType.ArrowSkin:
                ArrowSkinUnlock.Add(id);
                break;
        }
    }
    
    public SkinRuntimeData GetRuntimeData(string id, SkinType type)
    {
        return type switch
        {
            SkinType.CharacterSkin => GetOutfit(id),
            SkinType.ArrowSkin     => GetArrowSkin(id),
            SkinType.PenguinSkin   => GetPenguinSkin(id),
            _                      => null
        };
    }
    
    // Marketing
    public List<BoosterCardSO> UnlockAllBoosters()
    {
        var newCards = PlayerData.BoosterData.OnUnlockedAll(boosterDatabaseSO);
        return newCards;
    }
    
    public List<BoosterCardSO> OnBoosterWin()
    {
        var newCards = PlayerData.BoosterData.OnWin(boosterDatabaseSO);
        return newCards;
    }

    #endregion

    #region Open Folder

#if UNITY_EDITOR
    
    [Button("Open Folder")]
    private void GetFolder()
    {
        OpenFolder(BasePath);
        Debug.Log(BasePath);
    }

    private static void OpenFolder(string folderPath)
    {
        folderPath = Path.GetFullPath(folderPath);

        if (!Directory.Exists(folderPath))
        {
            Debug.LogWarning("Folder not found: " + folderPath);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo()
            {
                FileName = folderPath,
                UseShellExecute = true
            });
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Failed to open folder: " + ex);
        }
    }
#endif
    
    #endregion
}