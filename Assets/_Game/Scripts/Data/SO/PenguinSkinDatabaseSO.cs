using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(
    menuName = "DataConfig/Skin/Penguin Skin Database",
    fileName = "PenguinSkinDatabase"
)]
public class PenguinSkinDatabaseSO : SkinDatabaseSO<PenguinSkinDataSO>
{
#if UNITY_EDITOR
    
    [SerializeField] private string folderPath = "Assets/_Game/Data/Configs/PenguinSkin/";
    [SerializeField] private string gachaFolderPath = "Assets/_Game/Data/Configs/Gacha/Penguin/";
    
    private List<GachaItemSO> FindAllGachaItems()
    {
        var result = new List<GachaItemSO>();

        // ✅ Tìm tất cả asset type GachaItemSO trong folder (kể cả subfolder)
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:GachaItemSO", new[] { gachaFolderPath });

        foreach (var guid in guids)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            var so      = UnityEditor.AssetDatabase.LoadAssetAtPath<GachaItemSO>(path);
            if (so != null) result.Add(so);
        }

        return result;
    }

    [Button("Clear Object Null")]
    private void ClearObjectNull()
    {
        foreach (var so in skins.ToList())
        {
            if (so == null) skins.Remove(so);
        }
    }
    
    [Button("Spawn PenguinSkinDataSO")]
    private void SpawnItemByGachaItem()
    {
        if (!UnityEditor.AssetDatabase.IsValidFolder(folderPath))
            UnityEditor.AssetDatabase.CreateFolder("Assets/_Game/Data/Configs/", "PenguinSkin");

        var list = FindAllGachaItems();

        // ✅ Spawn thiếu
        while (skins.Count < list.Count)
        {
            var newItem = ScriptableObject.CreateInstance<PenguinSkinDataSO>();

            // ✅ Đặt tên trước khi tạo file
            newItem.name = $"PenguinSkinDataSO_{skins.Count}";

            string assetPath = $"{folderPath}{newItem.name}.asset";
            UnityEditor.AssetDatabase.CreateAsset(newItem, assetPath);
            skins.Add(newItem);
        }

        // ✅ Setup data + rename file nếu cần
        for (int i = 0; i < list.Count; i++)
        {
            var gacha = list[i];
            var item  = skins[i];

            item.OnSetUp(gacha.Id, gacha.Icon, gacha.Background, gacha.SkinType);

            // ✅ Đổi tên file luôn cho khớp
            string newName = $"PenguinSkinDataSO_{i+1}_{gacha.Id}";
            if (item.name != newName)
            {
                string path = UnityEditor.AssetDatabase.GetAssetPath(item);
                UnityEditor.AssetDatabase.RenameAsset(path, newName);
                item.name = newName;
            }

            // ✅ SetDirty từng item
            UnityEditor.EditorUtility.SetDirty(item);
        }

        UnityEditor.AssetDatabase.SaveAssets();
        UnityEditor.AssetDatabase.Refresh();
        UnityEditor.EditorUtility.SetDirty(this);

        Debug.Log($"Spawned/Updated {list.Count} PenguinSkinDataSO");
    }
#endif
}