using System.IO;
using UnityEngine;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Edit Tools/Arrow Skin Data Editor", fileName = "Arrow Skin Data Editor")]
public class ArrowSkinDataEditorSO : SkinDataEditorSO
{
    protected override string FilePath =>
        Path.Combine(Application.persistentDataPath, "arrowSkins.json");
}
#endif