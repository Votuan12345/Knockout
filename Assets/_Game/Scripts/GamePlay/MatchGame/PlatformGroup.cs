using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlatformGroup : MonoBehaviour
{
    [SerializeField] private List<Platform> platforms = new();
    [SerializeField] private Transform parentPlatform;
    // Cache By group
    private Dictionary<int, List<Platform>> _groupMap;
    private Vector3 _center;

    private void Awake()
    {
        Build();
    }

    private void Build()
    {
        _groupMap = new Dictionary<int, List<Platform>>();

        foreach (var p in platforms)
        {
            if (p == null) continue;
            if (!_groupMap.ContainsKey(p.ShrinkGroup))
                _groupMap[p.ShrinkGroup] = new List<Platform>();

            _groupMap[p.ShrinkGroup].Add(p);
        }

        // Tính center từ tất cả platform
        if (platforms.Count > 0)
        {
            Vector3 sum = Vector3.zero;
            foreach (var p in platforms) sum += p.transform.position;
            _center = sum / platforms.Count;
        }
    }

    public IReadOnlyList<Platform> GetAll()
        => platforms;

    public IReadOnlyList<Platform> GetByGroup(int group)
    {
        _groupMap.TryGetValue(group, out var list);
        return list ?? new List<Platform>();
    }

    public IReadOnlyList<Platform> GetAllActive()
        => platforms.Where(p => p.IsActive).ToList();

    public int GetMaxGroup()
        => _groupMap.Count > 0 ? _groupMap.Keys.Max() : 0;

    public Vector3 Center => _center;

#if UNITY_EDITOR
    [Sirenix.OdinInspector.Button("Auto Collect Platforms")]
    private void AutoCollect()
    {
        platforms = new List<Platform>(parentPlatform.GetComponentsInChildren<Platform>());
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}