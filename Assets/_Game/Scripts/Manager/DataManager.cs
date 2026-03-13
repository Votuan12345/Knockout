using Cysharp.Text;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class DataManager : Singleton<DataManager>
{
    private static string _playerFilePath;
    private static string _outfitFilePath;
    private static string _penguinSkinFilePath;
    private static string _arrowSkinFilePath;

    [Header("Configs")] 
    [SerializeField] private OutfitDatabaseSO outfitDatabaseSO;
    [SerializeField] private PenguinSkinDatabaseSO penguinSkinDatabaseSO;
    [SerializeField] private ArrowSkinDatabaseSO arrowSkinDatabaseSO;

    public PlayerData PlayerData { get; private set; }

    // Outfit
    public List<SkinRuntimeData> OutfitDatas { get; private set; } = new();
    public Dictionary<string, SkinRuntimeData> OutfitMap { get; private set; } = new();

    // Penguin Skin
    public List<SkinRuntimeData> PenguinSkinDatas { get; private set; } = new();
    public Dictionary<string, SkinRuntimeData> PenguinSkinMap { get; private set; } = new();

    // Arrow Skin
    public List<SkinRuntimeData> ArrowSkinDatas { get; private set; } = new();
    public Dictionary<string, SkinRuntimeData> ArrowSkinMap { get; private set; } = new();

    protected string BasePath => Application.persistentDataPath;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);

        _playerFilePath = Path.Combine(BasePath, "playerData.json");
        _outfitFilePath     = Path.Combine(BasePath, "outfits.json");
        _penguinSkinFilePath = Path.Combine(BasePath, "penguinSkins.json");
        _arrowSkinFilePath   = Path.Combine(BasePath, "arrowSkins.json");

        Init();
    }

    private void Init()
    {
        LoadPlayerData();
        LoadSkinData(
            _outfitFilePath,
            outfitDatabaseSO,
            OutfitDatas,
            OutfitMap
        );
        LoadSkinData(
            _penguinSkinFilePath,
            penguinSkinDatabaseSO,
            PenguinSkinDatas,
            PenguinSkinMap
        );
        LoadSkinData(
            _arrowSkinFilePath,
            arrowSkinDatabaseSO,
            ArrowSkinDatas,
            ArrowSkinMap
        );

        InitDefaultEquippedOutfit();
        InitDefaultEquippedPenguinSkin();
        InitDefaultEquippedArrowSkin();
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
        Dictionary<string, SkinRuntimeData> dataMap)
    {
        var wrapper = JsonDataHandler.LoadBase64<SkinRuntimeCollection>(filePath);

        var loaded = wrapper?.items ?? new List<SkinRuntimeData>();
        dataList.Clear();
        dataList.AddRange(loaded);

        dataMap.Clear();
        foreach (var data in dataList)
            dataMap[data.Id] = data;

        bool changed = ValidateSkinData(database, dataList, dataMap);
        if (changed)
            SaveSkinData(filePath, dataList);
    }

    #endregion

    #region Create / Validate Data

    private void InitDefaultEquippedOutfit()
    {
        if (PlayerData.HasOutfit()) return;

        foreach (var so in outfitDatabaseSO.GetAll())
        {
            if (!so.IsFree) continue;
            PlayerData.SetEquippedOutfitId(so.Id);
            return;
        }

        GameLogger.LogWarning("No free default outfit found.");
    }
    
    private void InitDefaultEquippedPenguinSkin()
    {
        if (PlayerData.HasPenguinSkin()) return;

        foreach (var so in penguinSkinDatabaseSO.GetAll())
        {
            if (!so.IsFree) continue;
            PlayerData.SetEquippedPenguinSkinId(so.Id);
            return;
        }

        GameLogger.LogWarning("No free default outfit found.");
    }

    private void InitDefaultEquippedArrowSkin()
    {
        if (PlayerData.HasArrowSkin()) return;

        foreach (var so in arrowSkinDatabaseSO.GetAll())
        {
            if (!so.IsFree) continue;
            PlayerData.SetEquippedArrowSkinId(so.Id);
            return;
        }

        GameLogger.LogWarning("No free default outfit found.");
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

    private OutfitDataSO GetDefaultFreeOutfitSO()
    {
        foreach (var so in outfitDatabaseSO.GetAllTyped())
        {
            if (so.IsFree)
                return so;
        }
        return null;
    }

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

    #endregion

    #region Open Folder

#if UNITY_EDITOR
    
    [Button("Open Folder")]
    private void GetFolder()
    {
        OpenFolder(BasePath);
        GameLogger.Log(BasePath);
    }

    private static void OpenFolder(string folderPath)
    {
        folderPath = Path.GetFullPath(folderPath);

        if (!Directory.Exists(folderPath))
        {
            GameLogger.LogWarning("Folder not found: " + folderPath);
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
            GameLogger.LogError("Failed to open folder: " + ex);
        }
    }
#endif
    
    #endregion
}