using UnityEngine;
using System.Collections.Generic;

public class PlayerAttackExecutor
{
    private readonly Transform owner;
    private IConeAttackSource attackSource;

    private readonly Collider[] overlapBuffer = new Collider[16];
    private readonly HashSet<Transform> hitThisAttack = new();

    public IConeAttackSource CurrentSource => attackSource;

    public PlayerAttackExecutor(Transform owner)
    {
        this.owner = owner;
    }

    public void SetAttackSource(IConeAttackSource source)
    {
        attackSource = source;
    }

    public void PerformAttack(HitInfo hit)
    {
        if (attackSource == null)
            return;

        hitThisAttack.Clear();

        Vector3 origin = attackSource.GetAttackOrigin();
        Vector3 forward = attackSource.GetAttackForward();
        float range = attackSource.Range;
        float angle = attackSource.Angle;

        float cosHalfAngle = Mathf.Cos(angle * 0.5f * Mathf.Deg2Rad);

        int count = Physics.OverlapSphereNonAlloc(
            origin,
            range,
            overlapBuffer,
            attackSource.TargetMask
        );

        for (int i = 0; i < count; i++)
        {
            var col = overlapBuffer[i];
            if (col == null)
                continue;
 
            Transform target = col.transform;

            if (target == owner)
                continue;

            if (!hitThisAttack.Add(target))
                continue;

            Vector3 dir = (target.position - origin).normalized;

            // Cone check
            if (Vector3.Dot(forward, dir) < cosHalfAngle)
                continue;


            if (!target.TryGetComponent<IHitReceiver>(out var receiver))
                continue;

            receiver.ApplyHit(hit);
        }
    }
}
