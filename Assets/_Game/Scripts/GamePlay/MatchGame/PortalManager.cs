using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    [SerializeField] private List<PortalPair> portalPairs = new();
    [SerializeField] private List<Platform> platforms = new();
    
    public void Init()
    {
        foreach (var pair in portalPairs)
            pair.Init();

        foreach (var pair in platforms)
        {
            pair.OnRestoreFromSnapshot += RestoreFromSnapshot;
        }
    }

    /// <summary>
    /// Deactivate tất cả portal thuộc groupId bị xóa
    /// </summary>
    public async UniTask DeactivateGroup(int groupId, float duration, CancellationToken token)
    {
        var tasks = new List<UniTask>();
        
        foreach (var pair in portalPairs)
        {
            if (pair.GroupId != groupId) continue;
            
            // Chỉ deactivate cái còn active
            if (pair.PortalA.IsActive) tasks.Add(pair.PortalA.Deactivate(duration, token));
            if (pair.PortalB.IsActive) tasks.Add(pair.PortalB.Deactivate(duration, token));
        }

        if (tasks.Count > 0)
            await UniTask.WhenAll(tasks);
    }

    private void RestoreFromSnapshot(Platform platform, PlatformSnapshot snapshot)
    {
        foreach (var pair in portalPairs)
        {
            if (pair.GroupId == platform.ShrinkGroup && snapshot.IsActive)
            {
                pair.Restart();
            }
        }
    }
    
    public void Restart()
    {
        foreach (var pair in portalPairs)
            pair.Restart();
    }

    private void OnDestroy()
    {
        foreach (var pair in platforms)
        {
            pair.OnRestoreFromSnapshot -= RestoreFromSnapshot;
        }
    }
}