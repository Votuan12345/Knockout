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
    
    public async UniTask DeactivateGroup(int groupId, float duration, CancellationToken token)
    {
        var tasks = new List<UniTask>();
        
        foreach (var pair in portalPairs)
        {
            if (pair.GroupId != groupId) continue;
            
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
    
    public List<Vector3> GetActivePortalPositions()
    {
        var result = new List<Vector3>();
        foreach (var pair in portalPairs)
        {
            if (pair.PortalA.IsActive) result.Add(pair.PortalA.TelePoint);
            if (pair.PortalB.IsActive) result.Add(pair.PortalB.TelePoint);
        }
        return result;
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