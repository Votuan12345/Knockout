using Cysharp.Text;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(
    menuName = "DataConfig/Skin/Arrow Skin Database",
    fileName = "ArrowSkinDatabase"
)]
public class ArrowSkinDatabaseSO : SkinDatabaseSO<ArrowSkinDataSO>
{
#if UNITY_EDITOR
    [Button("Set Arrow Skin")]
    private void SetupArrowSkin()
    {
        int i = 0;
        foreach (var arrow in skins)
        {
            arrow.SetId(ZString.Concat("arrow_", i+1));
            i++;
        }
    }

    [Button("Clear Arrow Skin")]
    private void ClearArrowSkin()
    {
        skins.Clear();
    }
#endif
}