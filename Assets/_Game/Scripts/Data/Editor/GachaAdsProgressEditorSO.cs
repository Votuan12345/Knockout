#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "Edit Tools/Gacha Ads Progress Editor", fileName = "Gacha Ads Progress Editor")]
public class GachaAdsProgressEditorSO : ScriptableObject
{
    public GachaAdsProgress gachaAdsProgress;
    
    protected string FilePath =>
        Path.Combine(Application.persistentDataPath, "gachaAds.json");
    
    [ButtonGroup("Data")]
    public void SaveUserData()
    {
        if (EditorUtility.DisplayDialog("Save Gacha Ads Progress Data", "Save this data?", "Yes", "No"))
        {
            JsonDataHandler.SaveBase64(gachaAdsProgress, FilePath);
            EditorUtility.SetDirty(this);
        }
    }

    [ButtonGroup("Data")]
    public void ReloadUserData()
    {
        var loaded = JsonDataHandler.LoadBase64<GachaAdsProgress>(FilePath);
        gachaAdsProgress = loaded ?? new GachaAdsProgress();
        EditorUtility.SetDirty(this);
    }

    [ButtonGroup("Data")]
    public void DeleteUserData()
    {
        if (EditorUtility.DisplayDialog("Delete Gacha Ads Progress Data", "Delete save?", "Yes", "No"))
        {
            JsonDataHandler.DeleteData(FilePath);
            gachaAdsProgress = new GachaAdsProgress();
            EditorUtility.SetDirty(this);
        }
    }
}


#endif