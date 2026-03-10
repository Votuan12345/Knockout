using System.IO;
using UnityEngine;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Edit Tools/Outfit Data Editor", fileName = "Outfit Data Editor")]
public class OutfitDataEditorSO : SkinDataEditorSO
{
    protected override string FilePath =>
        Path.Combine(Application.persistentDataPath, "outfits.json");
}
#endif