using System.Collections.Generic;
using UnityEngine;

public class AttackTrigger : MonoBehaviour
{
    protected readonly HashSet<Transform> targets = new();
    public bool HasTargets => targets.Count > 0;
    public IReadOnlyCollection<Transform> Targets => targets;

    public virtual void Clear()
    {
        targets.Clear();
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConst.PlayerTag) ||
            other.CompareTag(GameConst.NpcTag))
        {
            targets.Add(other.transform);
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        targets.Remove(other.transform);
    }

    protected virtual void OnDisable()
    {
        targets.Clear();
    }
}
