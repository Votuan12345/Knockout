#if UNITY_EDITOR
// Editor/TextureToMaterialTool.cs
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class TextureToMaterialTool : EditorWindow
{
    // ─── Settings ───
    private List<Texture2D> textures = new List<Texture2D>();
    private string outputFolder = "Assets/_Game/Materials";
    private string shaderName   = "Universal Render Pipeline/Lit";
    private string namePrefix   = "";
    private string nameSuffix   = "_Mat";
    private bool   overwrite    = false;

    private Vector2 mainScroll;
    private Vector2 listScroll;
    private bool    listExpanded = true;
    private bool    showLog      = false;
    private Vector2 logScroll;
    private List<string> buildLog = new List<string>();

    // Validation
    private List<string> validationErrors   = new List<string>();
    private List<string> validationWarnings = new List<string>();
    private bool validated = false;

    [MenuItem("Tools/Texture To Material")]
    public static void Open() => GetWindow<TextureToMaterialTool>("Texture → Material");

    // ─────────────────────────────────────────────
    // GUI
    // ─────────────────────────────────────────────
    private void OnGUI()
    {
        mainScroll = EditorGUILayout.BeginScrollView(mainScroll);

        DrawHeader();
        EditorGUILayout.Space(6);
        DrawTextureList();
        EditorGUILayout.Space(6);
        DrawOutputSettings();
        EditorGUILayout.Space(6);
        DrawValidationPanel();
        EditorGUILayout.Space(8);
        DrawActionButtons();
        EditorGUILayout.Space(6);
        DrawLog();

        EditorGUILayout.EndScrollView();
    }

    private void DrawHeader()
    {
        EditorGUILayout.LabelField("Texture → Material Tool", EditorStyles.whiteLargeLabel);
        EditorGUILayout.LabelField("Tạo Material từ Texture, shader URP/Lit, gán vào Base Map",
            EditorStyles.miniLabel);
        DrawSeparator();
    }

    // ─── Texture List ───
    private void DrawTextureList()
    {
        EditorGUILayout.BeginHorizontal();
        listExpanded = EditorGUILayout.Foldout(
            listExpanded,
            $"① Textures ({textures.Count} file)",
            true,
            EditorStyles.foldoutHeader);

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("+ Add", GUILayout.Width(52)))
        {
            textures.Add(null);
            ResetValidation();
        }

        if (textures.Count > 0)
        {
            GUI.color = new Color(1f, 0.6f, 0.6f);
            if (GUILayout.Button("Clear All", GUILayout.Width(70)))
            {
                textures.Clear();
                ResetValidation();
            }
            GUI.color = Color.white;
        }

        EditorGUILayout.EndHorizontal();

        if (!listExpanded) return;

        // ── Drag & Drop Zone ──
        Rect dropRect = EditorGUILayout.GetControlRect(false, 50);
        GUI.Box(dropRect, "↓  Kéo thả nhiều Texture vào đây  ↓", EditorStyles.helpBox);

        Event evt = Event.current;
        if (dropRect.Contains(evt.mousePosition))
        {
            if (evt.type == EventType.DragUpdated)
            {
                bool hasValid = DragAndDrop.objectReferences.Any(o => o is Texture2D);
                DragAndDrop.visualMode = hasValid
                    ? DragAndDropVisualMode.Copy
                    : DragAndDropVisualMode.Rejected;
                evt.Use();
            }
            else if (evt.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                int added = 0, skipped = 0;

                foreach (var obj in DragAndDrop.objectReferences)
                {
                    var tex = obj as Texture2D;
                    if (tex == null) continue;
                    if (textures.Contains(tex)) { skipped++; continue; }
                    textures.Add(tex);
                    added++;
                }

                if (added > 0)   Log($"Đã thêm {added} texture.");
                if (skipped > 0) LogWarn($"Bỏ qua {skipped} texture trùng.");

                ResetValidation();
                evt.Use();
            }

            if (evt.type == EventType.Repaint
                && DragAndDrop.visualMode == DragAndDropVisualMode.Copy)
            {
                EditorGUI.DrawRect(dropRect, new Color(0.3f, 0.7f, 0.3f, 0.2f));
                Handles.BeginGUI();
                Handles.DrawSolidRectangleWithOutline(
                    dropRect, Color.clear, new Color(0.3f, 0.9f, 0.3f, 0.9f));
                Handles.EndGUI();
            }
        }

        EditorGUILayout.Space(2);

        if (textures.Count == 0)
        {
            EditorGUILayout.LabelField("— Chưa có Texture nào —",
                EditorStyles.centeredGreyMiniLabel);
            return;
        }

        // ── Scrollable list, tối đa 8 row ──
        float rowH   = 20f;
        float maxRow = 8f;
        float listH  = Mathf.Min(textures.Count, maxRow) * rowH;

        listScroll = EditorGUILayout.BeginScrollView(
            listScroll, GUILayout.Height(listH + 4));

        for (int i = 0; i < textures.Count; i++)
        {
            EditorGUILayout.BeginHorizontal(GUILayout.Height(rowH));

            GUILayout.Label($"{i + 1}.", EditorStyles.miniLabel, GUILayout.Width(24));

            EditorGUI.BeginChangeCheck();
            textures[i] = (Texture2D)EditorGUILayout.ObjectField(
                textures[i], typeof(Texture2D), false);
            if (EditorGUI.EndChangeCheck()) ResetValidation();

            // Preview tên material sẽ tạo
            if (textures[i] != null)
            {
                string matName = namePrefix + textures[i].name + nameSuffix;
                GUI.color = new Color(0.7f, 0.7f, 0.7f);
                GUILayout.Label($"→ {matName}", EditorStyles.miniLabel, GUILayout.Width(160));
                GUI.color = Color.white;
            }

            GUI.color = new Color(1f, 0.5f, 0.5f);
            if (GUILayout.Button("✕", GUILayout.Width(20), GUILayout.Height(18)))
            {
                textures.RemoveAt(i);
                ResetValidation();
                EditorGUILayout.EndHorizontal();
                break;
            }
            GUI.color = Color.white;

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();

        if (textures.Count > maxRow)
            EditorGUILayout.LabelField(
                $"Hiển thị {(int)maxRow}/{textures.Count} — cuộn để xem thêm",
                EditorStyles.centeredGreyMiniLabel);
    }

    // ─── Output Settings ───
    private void DrawOutputSettings()
    {
        GUILayout.Label("② Output Settings", EditorStyles.boldLabel);

        // Shader
        EditorGUI.BeginChangeCheck();
        shaderName = EditorGUILayout.TextField("Shader", shaderName);

        // Validate shader tồn tại
        Shader s = Shader.Find(shaderName);
        if (s == null)
        {
            GUI.color = new Color(1f, 0.6f, 0.4f);
            EditorGUILayout.LabelField("⚠ Shader không tìm thấy trong project!", EditorStyles.miniLabel);
            GUI.color = Color.white;
        }
        else
        {
            GUI.color = new Color(0.5f, 1f, 0.5f);
            EditorGUILayout.LabelField("✓ Shader hợp lệ", EditorStyles.miniLabel);
            GUI.color = Color.white;
        }

        EditorGUILayout.Space(4);

        // Prefix / Suffix
        EditorGUILayout.BeginHorizontal();
        namePrefix = EditorGUILayout.TextField("Prefix", namePrefix, GUILayout.Width(180));
        GUILayout.Label("_TextureName_", EditorStyles.centeredGreyMiniLabel);
        nameSuffix = EditorGUILayout.TextField("Suffix", nameSuffix, GUILayout.Width(180));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);

        // Output folder
        EditorGUILayout.BeginHorizontal();
        outputFolder = EditorGUILayout.TextField("Save Folder", outputFolder);
        if (GUILayout.Button("…", GUILayout.Width(24)))
            BrowseFolder(ref outputFolder);
        EditorGUILayout.EndHorizontal();

        // Overwrite
        overwrite = EditorGUILayout.Toggle("Overwrite nếu đã tồn tại", overwrite);

        if (EditorGUI.EndChangeCheck()) ResetValidation();

        // Preview
        if (textures.Count > 0 && textures[0] != null)
        {
            string sample = $"{outputFolder}/{namePrefix}{textures[0].name}{nameSuffix}.mat";
            EditorGUILayout.LabelField("Preview", sample, EditorStyles.miniLabel);
        }
    }

    // ─── Validation ───
    private void DrawValidationPanel()
    {
        DrawSeparator();

        if (!validated)
        {
            EditorGUILayout.HelpBox("Nhấn 'Validate' để kiểm tra trước khi tạo.", MessageType.None);
            return;
        }

        if (validationErrors.Count == 0 && validationWarnings.Count == 0)
        {
            EditorGUILayout.HelpBox("✓ Tất cả kiểm tra đều qua. Sẵn sàng tạo!", MessageType.Info);
            return;
        }

        foreach (var e in validationErrors)   EditorGUILayout.HelpBox("✗ " + e, MessageType.Error);
        foreach (var w in validationWarnings) EditorGUILayout.HelpBox("⚠ " + w, MessageType.Warning);
    }

    private void DrawActionButtons()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Validate", GUILayout.Height(30)))
            RunValidation();

        bool canBuild = validated && validationErrors.Count == 0;
        GUI.enabled = canBuild;
        GUI.color   = canBuild ? new Color(0.4f, 0.9f, 0.4f) : Color.white;
        if (GUILayout.Button("▶  Create Materials", GUILayout.Height(30)))
            CreateMaterials();
        GUI.color   = Color.white;
        GUI.enabled = true;

        EditorGUILayout.EndHorizontal();
    }

    // ─── Log ───
    private void DrawLog()
    {
        if (buildLog.Count == 0) return;

        showLog = EditorGUILayout.Foldout(showLog,
            $"Log ({buildLog.Count} entries)", true);

        if (!showLog) return;

        logScroll = EditorGUILayout.BeginScrollView(logScroll, GUILayout.MaxHeight(150));
        foreach (var line in buildLog)
        {
            GUI.color = line.StartsWith("[ERR]") ? Color.red
                      : line.StartsWith("[WRN]") ? Color.yellow
                      : Color.white;
            EditorGUILayout.LabelField(line, EditorStyles.miniLabel);
        }
        GUI.color = Color.white;
        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("Clear Log", GUILayout.Width(80)))
            buildLog.Clear();
    }

    // ─────────────────────────────────────────────
    // Validation Logic
    // ─────────────────────────────────────────────
    private void RunValidation()
    {
        validationErrors.Clear();
        validationWarnings.Clear();

        if (textures.Count == 0)
            validationErrors.Add("Chưa có texture nào.");

        for (int i = 0; i < textures.Count; i++)
            if (textures[i] == null)
                validationErrors.Add($"Texture {i + 1} chưa được gán.");

        // Duplicate texture
        var dupes = textures
            .Where(t => t != null)
            .GroupBy(t => t)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key.name);
        foreach (var d in dupes)
            validationWarnings.Add($"Texture '{d}' bị trùng trong danh sách.");

        // Shader
        if (string.IsNullOrWhiteSpace(shaderName))
            validationErrors.Add("Shader name không được để trống.");
        else if (Shader.Find(shaderName) == null)
            validationErrors.Add($"Shader '{shaderName}' không tồn tại trong project.");

        // Output folder
        if (!outputFolder.StartsWith("Assets"))
            validationErrors.Add("Save Folder phải bắt đầu bằng 'Assets'.");

        // Check overwrite
        if (!overwrite)
        {
            foreach (var tex in textures.Where(t => t != null))
            {
                string matPath = $"{outputFolder}/{namePrefix}{tex.name}{nameSuffix}.mat";
                if (AssetDatabase.LoadAssetAtPath<Material>(matPath) != null)
                    validationWarnings.Add($"'{namePrefix}{tex.name}{nameSuffix}.mat' đã tồn tại → sẽ bị bỏ qua.");
            }
        }

        validated = true;
        Repaint();
    }

    // ─────────────────────────────────────────────
    // Core Logic
    // ─────────────────────────────────────────────
    private void CreateMaterials()
    {
        buildLog.Clear();
        showLog = true;

        Shader shader = Shader.Find(shaderName);
        if (shader == null)
        {
            LogError($"Shader '{shaderName}' không tìm thấy, hủy.");
            return;
        }

        EnsureFolder(outputFolder);

        int created = 0;
        int skipped = 0;

        try
        {
            AssetDatabase.StartAssetEditing();

            foreach (var tex in textures.Where(t => t != null))
            {
                string matName = namePrefix + tex.name + nameSuffix;
                string matPath = $"{outputFolder}/{matName}.mat";

                // Kiểm tra overwrite
                if (!overwrite && AssetDatabase.LoadAssetAtPath<Material>(matPath) != null)
                {
                    LogWarn($"Bỏ qua '{matName}.mat' (đã tồn tại, overwrite = off).");
                    skipped++;
                    continue;
                }

                // Tạo material
                var mat = new Material(shader);
                mat.name = matName;

                // Gán texture vào Base Map (_BaseMap là property name của URP/Lit)
                mat.SetTexture("_BaseMap", tex);

                // Đồng thời set _MainTex để tương thích Built-in nếu cần
                mat.SetTexture("_MainTex", tex);

                AssetDatabase.CreateAsset(mat, matPath);
                Log($"Tạo: '{matPath}'");
                created++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        Log($"Hoàn tất — {created} material tạo mới, {skipped} bỏ qua.");

        // Ping folder output
        var folder = AssetDatabase.LoadAssetAtPath<Object>(outputFolder);
        if (folder != null) EditorGUIUtility.PingObject(folder);

        EditorUtility.DisplayDialog(
            "Hoàn Tất",
            $"Tạo mới: {created} material\nBỏ qua: {skipped}\nFolder: {outputFolder}",
            "OK");
    }

    // ─────────────────────────────────────────────
    // Helpers
    // ─────────────────────────────────────────────
    private void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    private void BrowseFolder(ref string target)
    {
        string chosen = EditorUtility.OpenFolderPanel("Chọn thư mục", "Assets", "");
        if (!string.IsNullOrEmpty(chosen) && chosen.StartsWith(Application.dataPath))
        {
            target = "Assets" + chosen.Substring(Application.dataPath.Length);
            ResetValidation();
            Repaint();
        }
    }

    private void ResetValidation()
    {
        validated = false;
        validationErrors.Clear();
        validationWarnings.Clear();
    }

    private void Log(string msg)      => buildLog.Add("[OK]  " + msg);
    private void LogWarn(string msg)  => buildLog.Add("[WRN] " + msg);
    private void LogError(string msg) => buildLog.Add("[ERR] " + msg);

    private void DrawSeparator()
    {
        EditorGUILayout.Space(2);
        Rect r = EditorGUILayout.GetControlRect(false, 1);
        EditorGUI.DrawRect(r, new Color(0.5f, 0.5f, 0.5f, 0.4f));
        EditorGUILayout.Space(2);
    }
}
#endif