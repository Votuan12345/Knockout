using System.Collections.Generic;
using UnityEngine;

public class AttackExecutor
{
    private readonly Transform owner;
    private IAttackSource attackSource;

    private readonly HashSet<Transform> hitThisAttack = new();

    public AttackExecutor(Transform owner)
    {
        this.owner = owner;
    }

    public void SetAttackSource(IAttackSource source)
    {
        attackSource = source;
    }

    public void PerformAttack(HitInfo hit)
    {
        if (attackSource == null)
            return;

        var trigger = attackSource.AttackTrigger;
        if (trigger == null || !trigger.HasTargets)
            return;

        hitThisAttack.Clear();

        foreach (var target in trigger.Targets)
        {
            if (target == null || target == owner)
                continue;

            if (!hitThisAttack.Add(target))
                continue;

            if (!target.TryGetComponent<IHitReceiver>(out var actor))
                continue;

            actor.ApplyHit(hit);
        }
    }
}
