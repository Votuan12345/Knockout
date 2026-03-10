using Sirenix.OdinInspector;
using System.IO;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Edit Tools/Play Data Editor", fileName = "Play Data Editor")]
public class PlayDataEditorSO : ScriptableObject
{
    public PlayerData playData;

    private string PlayerFilePath =>
        Path.Combine(Application.persistentDataPath, "playerData.json");

    [ButtonGroup("Data")]
    public void SaveUserData()
    {
        if (EditorUtility.DisplayDialog("Save Play Data", "Save this data?", "Yes", "No"))
        {
            JsonDataHandler.SaveBase64(playData, PlayerFilePath);
            EditorUtility.SetDirty(this);
        }
    }

    [ButtonGroup("Data")]
    public void ReloadUserData()
    {
        var loaded = JsonDataHandler.LoadBase64<PlayerData>(PlayerFilePath);
        playData = loaded ?? new PlayerData();
        EditorUtility.SetDirty(this);
    }

    [ButtonGroup("Data")]
    public void DeleteUserData()
    {
        if (EditorUtility.DisplayDialog("Delete Player Data", "Delete save?", "Yes", "No"))
        {
            JsonDataHandler.DeleteData(PlayerFilePath);
            playData = new PlayerData();
            EditorUtility.SetDirty(this);
        }
    }
}
#endif
