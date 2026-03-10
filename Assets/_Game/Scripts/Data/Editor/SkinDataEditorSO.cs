using Sirenix.OdinInspector;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
public abstract class SkinDataEditorSO : ScriptableObject
{
    [OnValueChanged(nameof(OnSearchChanged))]
    [LabelText("Search by ID")]
    public string searchId = "";

    [Space(10)]
    [ShowIf(nameof(HasSearchResult))]
    [BoxGroup("Search Result")]
    [ShowInInspector]
    private SkinRuntimeData searchResult;

    [Space(10)]
    public SkinRuntimeCollection skinCollection;
    
    protected abstract string FilePath { get; }

    private bool HasSearchResult => searchResult != null;

    private void OnSearchChanged()
    {
        if (string.IsNullOrEmpty(searchId) || skinCollection?.items == null)
        {
            searchResult = null;
            return;
        }

        searchResult = skinCollection.items.FirstOrDefault(x => x.Id.Contains(searchId));
    }

    [ButtonGroup("Data")]
    public void SaveData()
    {
        if (EditorUtility.DisplayDialog("Save Skin Data", "Save this data?", "Yes", "No"))
        {
            JsonDataHandler.SaveBase64(skinCollection, FilePath);
            EditorUtility.SetDirty(this);
        }
    }

    [ButtonGroup("Data")]
    public void ReloadData()
    {
        var loaded = JsonDataHandler.LoadBase64<SkinRuntimeCollection>(FilePath);
        skinCollection = loaded ?? new SkinRuntimeCollection();
        OnSearchChanged();
        EditorUtility.SetDirty(this);
    }

    [ButtonGroup("Data")]
    public void DeleteData()
    {
        if (EditorUtility.DisplayDialog("Delete Skin Data", "Delete save?", "Yes", "No"))
        {
            JsonDataHandler.DeleteData(FilePath);
            skinCollection = new SkinRuntimeCollection();
            searchResult   = null;
            EditorUtility.SetDirty(this);
        }
    }
}
#endif