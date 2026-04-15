#if UNITY_EDITOR
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

public class SpawnPointArrangerTool : OdinEditorWindow
{
    [MenuItem("Tools/Spawn Point Arranger")]
    public static void Open() => GetWindow<SpawnPointArrangerTool>("Spawn Point Arranger");

    public enum ArrangeShape { Circle, Square }

    [Title("Targets")]
    [InfoBox("Kéo các Transform cần sắp xếp vào đây")]
    [ListDrawerSettings(ShowIndexLabels = true)]
    public List<Transform> points = new();

    [Title("Shape Settings")]
    public ArrangeShape shape = ArrangeShape.Circle;

    [ShowIf(nameof(shape), ArrangeShape.Circle)]
    [LabelText("Radius"), MinValue(0.1f)]
    public float radius = 5f;

    [ShowIf(nameof(shape), ArrangeShape.Square)]
    [LabelText("Side Length"), MinValue(0.1f)]
    public float sideLength = 8f;

    [Title("Options")]
    [LabelText("Face Center")]
    [Tooltip("Xoay mặt về tâm (true) hay quay lưng về tâm (false)")]
    public bool faceCenter = true;

    [LabelText("Center Point (optional)")]
    [Tooltip("Để trống sẽ dùng Vector3.zero")]
    public Transform centerOverride;

    // =============================================
    // Preview
    // =============================================

    [Title("Preview")]
    [ToggleLeft]
    public bool showPreview = true;

    [ReadOnly, ShowInInspector, HideLabel]
    [InfoBox("Preview hiển thị trên Scene View khi bật showPreview")]
    private string _previewNote = "";

    // =============================================
    // Apply
    // =============================================

    [Button(ButtonSizes.Large), GUIColor(0.4f, 0.9f, 0.4f)]
    private void Apply()
    {
        if (points == null || points.Count == 0)
        {
            Debug.LogWarning("[SpawnArranger] Không có point nào.");
            return;
        }

        var positions = CalculatePositions();
        Vector3 center = centerOverride != null ? centerOverride.position : Vector3.zero;

        Undo.RecordObjects(points.ToArray(), "Arrange Spawn Points");

        for (int i = 0; i < points.Count; i++)
        {
            if (points[i] == null) continue;

            // Set position (giữ nguyên Y)
            Vector3 newPos = positions[i];
            newPos.y = points[i].position.y;
            points[i].position = newPos;

            // Set rotation Y only
            Vector3 dir = faceCenter
                ? (center - newPos)
                : (newPos - center);

            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                float yAngle = Quaternion.LookRotation(dir.normalized).eulerAngles.y;
                points[i].rotation = Quaternion.Euler(0f, yAngle, 0f);
            }
        }

        Debug.Log($"[SpawnArranger] Đã sắp xếp {points.Count} points theo {shape}.");
    }

    [Button(ButtonSizes.Medium), GUIColor(0.9f, 0.6f, 0.3f)]
    private void CollectChildrenFromSelected()
    {
        points.Clear();
        foreach (var go in Selection.gameObjects)
        {
            foreach (Transform child in go.transform)
                points.Add(child);
        }
        Debug.Log($"[SpawnArranger] Collected {points.Count} children.");
    }

    [Button(ButtonSizes.Medium), GUIColor(0.9f, 0.4f, 0.4f)]
    private void Clear() => points.Clear();

    // =============================================
    // Calculate
    // =============================================

    private List<Vector3> CalculatePositions()
    {
        var result = new List<Vector3>();
        Vector3 center = centerOverride != null ? centerOverride.position : Vector3.zero;
        int count = points.Count;

        if (shape == ArrangeShape.Circle)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = i * 360f / count * Mathf.Deg2Rad;
                float x = center.x + Mathf.Sin(angle) * radius;
                float z = center.z + Mathf.Cos(angle) * radius;
                result.Add(new Vector3(x, center.y, z));
            }
        }
        else // Square
        {
            result.AddRange(DistributeOnSquare(center, sideLength, count));
        }

        return result;
    }

    /// <summary>
    /// Phân bố đều các điểm trên 4 cạnh hình vuông.
    /// </summary>
    private static List<Vector3> DistributeOnSquare(Vector3 center, float side, int count)
    {
        var result    = new List<Vector3>();
        float half    = side / 2f;
        float perimeter = side * 4f;
        float spacing = perimeter / count;

        for (int i = 0; i < count; i++)
        {
            float dist = i * spacing;
            Vector3 pos;

            if (dist < side) // cạnh trên: -half → +half (z = +half)
            {
                pos = new Vector3(center.x - half + dist, center.y, center.z + half);
            }
            else if (dist < side * 2f) // cạnh phải: top → bottom (x = +half)
            {
                float t = dist - side;
                pos = new Vector3(center.x + half, center.y, center.z + half - t);
            }
            else if (dist < side * 3f) // cạnh dưới: +half → -half (z = -half)
            {
                float t = dist - side * 2f;
                pos = new Vector3(center.x + half - t, center.y, center.z - half);
            }
            else // cạnh trái: bottom → top (x = -half)
            {
                float t = dist - side * 3f;
                pos = new Vector3(center.x - half, center.y, center.z - half + t);
            }

            result.Add(pos);
        }

        return result;
    }

    // =============================================
    // Gizmos Preview
    // =============================================

    private new void OnEnable()  => SceneView.duringSceneGui += OnSceneGUI;
    private new void OnDisable() => SceneView.duringSceneGui -= OnSceneGUI;

    private void OnSceneGUI(SceneView view)
    {
        if (!showPreview || points == null || points.Count == 0) return;

        var positions = CalculatePositions();
        Vector3 center = centerOverride != null ? centerOverride.position : Vector3.zero;

        Handles.color = new Color(0.3f, 0.9f, 1f, 0.8f);

        for (int i = 0; i < positions.Count; i++)
        {
            Vector3 pos = positions[i];
            // Giữ Y theo point thực tế nếu có
            if (i < points.Count && points[i] != null)
                pos.y = points[i].position.y;

            // Vẽ sphere
            Handles.SphereHandleCap(0, pos, Quaternion.identity, 0.25f, EventType.Repaint);

            // Vẽ số thứ tự
            Handles.Label(pos + Vector3.up * 0.4f,
                $"{i}", new GUIStyle
                {
                    normal  = { textColor = Color.yellow },
                    fontSize = 12,
                    fontStyle = FontStyle.Bold
                });

            // Vẽ hướng nhìn
            Vector3 dir = faceCenter ? (center - pos) : (pos - center);
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Handles.color = new Color(1f, 0.5f, 0.2f, 0.8f);
                Handles.ArrowHandleCap(0, pos,
                    Quaternion.LookRotation(dir.normalized),
                    0.8f, EventType.Repaint);
            }

            // Nối các điểm
            if (i > 0)
            {
                Vector3 prev = positions[i - 1];
                if (i - 1 < points.Count && points[i - 1] != null)
                    prev.y = points[i - 1].position.y;

                Handles.color = new Color(0.3f, 0.9f, 1f, 0.3f);
                Handles.DrawLine(prev, pos);
            }
        }

        // Vẽ shape outline
        if (shape == ArrangeShape.Circle)
        {
            Handles.color = new Color(1f, 1f, 1f, 0.15f);
            Handles.DrawWireDisc(center, Vector3.up, radius);
        }
        else
        {
            Handles.color = new Color(1f, 1f, 1f, 0.15f);
            float h = sideLength / 2f;
            var corners = new Vector3[]
            {
                center + new Vector3(-h, 0,  h),
                center + new Vector3( h, 0,  h),
                center + new Vector3( h, 0, -h),
                center + new Vector3(-h, 0, -h),
                center + new Vector3(-h, 0,  h),
            };
            Handles.DrawPolyLine(corners);
        }

        view.Repaint();
    }
}
#endif