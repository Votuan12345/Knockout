#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

public class LevelDataImporter : EditorWindow
{
    private string     _savePath     = "Assets/_Game/Data/Configs/LevelData";
    private string     _databasePath = "Assets/_Game/Data/Configs/LevelDatabase.asset";
    private TextAsset  _jsonFile;
    private LevelDatabaseSO _database;

    [MenuItem("Tools/Level Data Importer")]
    public static void Open() => GetWindow<LevelDataImporter>("Level Data Importer");

    private void OnGUI()
    {
        GUILayout.Label("Level Data Importer", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        _jsonFile = (TextAsset)EditorGUILayout.ObjectField(
            "JSON File", _jsonFile, typeof(TextAsset), false);

        _database = (LevelDatabaseSO)EditorGUILayout.ObjectField(
            "Database (optional)", _database, typeof(LevelDatabaseSO), false);

        EditorGUILayout.Space();
        GUILayout.Label("Paths", EditorStyles.boldLabel);
        _savePath     = EditorGUILayout.TextField("SO Save Path",     _savePath);
        _databasePath = EditorGUILayout.TextField("Database Path",    _databasePath);

        EditorGUILayout.Space();

        GUI.enabled = _jsonFile != null;
        if (GUILayout.Button("Import & Generate SOs", GUILayout.Height(36)))
            Import();
        GUI.enabled = true;
    }

    private void Import()
    {
        var entries = ParseManual(_jsonFile.text);
        if (entries == null || entries.Count == 0)
        {
            Debug.LogError("[LevelDataImporter] Parse JSON thất bại hoặc rỗng.");
            return;
        }

        // Tạo thư mục SO save path
        EnsureFolder(_savePath);

        // Load database từ field, nếu không có thì load từ path, nếu không có thì tạo mới
        if (_database == null)
            _database = AssetDatabase.LoadAssetAtPath<LevelDatabaseSO>(_databasePath);

        if (_database == null)
        {
            EnsureFolder(Path.GetDirectoryName(_databasePath).Replace('\\', '/'));
            _database = ScriptableObject.CreateInstance<LevelDatabaseSO>();
            AssetDatabase.CreateAsset(_database, _databasePath);
            Debug.Log($"[LevelDataImporter] Tạo mới database tại {_databasePath}");
        }

        var createdSOs = new List<LevelDataSO>();

        for (int i = 0; i < entries.Count; i++)
        {
            var entry   = entries[i];
            bool isLoop = entry.Level_Raw == "Loop lại";
            int  level  = isLoop ? entries.Count : (int.TryParse(entry.Level_Raw, out int lv) ? lv : i + 1);

            string assetName = isLoop ? "Level_Loop" : $"Level_{level:D2}";
            string assetPath = $"{_savePath}/{assetName}.asset";

            var so = AssetDatabase.LoadAssetAtPath<LevelDataSO>(assetPath);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<LevelDataSO>();
                AssetDatabase.CreateAsset(so, assetPath);
            }

            so.level        = level;
            so.playerCount  = entry.TotalPlayer;
            so.difficulty   = ParseDifficulty(entry.Difficulty);
            so.randomMap    = entry.Map == "Random Map";
            so.fixedMapId   = so.randomMap ? default : ParseMapId(entry.Map);
            
            so.attackCount  = so.randomMap ? 0 : entry.AttackCount;
            so.randomCount  = so.randomMap ? 0 : entry.RandomCount;
            so.hideCount    = so.randomMap ? 0 : entry.HideCount;

            EditorUtility.SetDirty(so);
            createdSOs.Add(so);
        }

        // Gán vào database
        var serialized = new SerializedObject(_database);
        var levelsProp = serialized.FindProperty("levels");

        levelsProp.ClearArray();
        for (int i = 0; i < createdSOs.Count; i++)
        {
            levelsProp.InsertArrayElementAtIndex(i);
            levelsProp.GetArrayElementAtIndex(i).objectReferenceValue = createdSOs[i];
        }

        serialized.ApplyModifiedProperties();

        _database.ValidateLevels();

        EditorUtility.SetDirty(_database);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[LevelDataImporter] Import thành công {createdSOs.Count} levels.");
        EditorUtility.DisplayDialog("Done", $"Import thành công {createdSOs.Count} levels!", "OK");
    }

    // =============================================
    // Folder helper
    // =============================================

    private static void EnsureFolder(string path)
    {
        // path ví dụ: "Assets/_Game/Levels"
        var parts  = path.Split('/');
        string current = parts[0]; // "Assets"

        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    // =============================================
    // Parse helpers
    // =============================================

    private static Difficulty ParseDifficulty(string raw) => raw switch
    {
        "Tutorial" => Difficulty.Tutorial,
        "Easy"     => Difficulty.Easy,
        "Normal"   => Difficulty.Normal,
        "Hard"     => Difficulty.Hard,
        _          => Difficulty.Normal
    };

    private static MapId ParseMapId(string raw) => raw switch
    {
        "Frozen Island"  => MapId.IceArena,
        "Frozen IsLand"  => MapId.IceArena,
        "Color Land"     => MapId.ColorArena,
        "Bubble Gum"     => MapId.BubbleGumArena,
        "Lava Arena"     => MapId.VolcanoArena,
        "Polar Portals"  => MapId.PolarPortalsArena,
        _                => default
    };

    private static List<LevelJsonEntry> ParseManual(string json)
    {
        var result  = new List<LevelJsonEntry>();
        var objects = json.Split(new[] { "{" }, System.StringSplitOptions.RemoveEmptyEntries);

        foreach (var obj in objects)
        {
            if (!obj.Contains("Level")) continue;

            var entry = new LevelJsonEntry
            {
                Level_Raw   = ExtractString(obj, "Level"),
                TotalPlayer = ExtractInt(obj, "Tổng player"),
                Difficulty  = ExtractString(obj, "Độ khó"),
                Map         = ExtractString(obj, "Map"),
                AttackCount = ExtractInt(obj, "Tấn công"),
                RandomCount = ExtractInt(obj, "Mix"),
                HideCount   = ExtractInt(obj, "Trốn")  
            };

            if (string.IsNullOrEmpty(entry.Level_Raw)) continue;
            result.Add(entry);
        }

        return result;
    }

    /// Lấy giá trị string: "key": "value"
    private static string ExtractString(string obj, string key)
    {
        string search = $"\"{key}\"";
        int keyIdx    = obj.IndexOf(search);
        if (keyIdx < 0) return "";

        int colonIdx = obj.IndexOf(':', keyIdx + search.Length);
        if (colonIdx < 0) return "";

        int quoteOpen = obj.IndexOf('"', colonIdx + 1);
        if (quoteOpen < 0) return "";

        int quoteClose = obj.IndexOf('"', quoteOpen + 1);
        if (quoteClose < 0) return "";

        return obj.Substring(quoteOpen + 1, quoteClose - quoteOpen - 1);
    }

    /// Lấy giá trị số nguyên: "key": 123
    private static int ExtractInt(string obj, string key)
    {
        string search = $"\"{key}\"";
        int keyIdx    = obj.IndexOf(search);
        if (keyIdx < 0) return 0;

        int colonIdx = obj.IndexOf(':', keyIdx + search.Length);
        if (colonIdx < 0) return 0;

        // Bỏ qua space/newline sau dấu :
        int numStart = colonIdx + 1;
        while (numStart < obj.Length && !char.IsDigit(obj[numStart])) numStart++;

        int numEnd = numStart;
        while (numEnd < obj.Length && char.IsDigit(obj[numEnd])) numEnd++;

        return int.TryParse(obj.Substring(numStart, numEnd - numStart), out int val) ? val : 0;
    }

    // =============================================
    // JSON model
    // =============================================

    private class LevelJsonEntry
    {
        public string Level_Raw;
        public int    TotalPlayer;
        public string Difficulty;
        public string Map;
        public int    AttackCount; 
        public int    RandomCount;
        public int    HideCount;  
    }
}
#endif