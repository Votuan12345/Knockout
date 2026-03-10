using System.IO;
using UnityEngine;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Edit Tools/Penguin Skin Data Editor", fileName = "Penguin Skin Data Editor")]
public class PenguinSkinDataEditorSO : SkinDataEditorSO
{
    protected override string FilePath =>
        Path.Combine(Application.persistentDataPath, "penguinSkins.json");
}
#endif