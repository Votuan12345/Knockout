using UnityEngine;

public class PlayerAttackSource : IConeAttackSource
{
    private readonly Transform owner;

    public float range;
    public float angle;
    public LayerMask targetMask;
    
    public PlayerAttackSource(Transform owner, float  range, float angle, LayerMask targetMask)
    {
        this.owner = owner;
        this.range = range;
        this.angle = angle;
        this.targetMask = targetMask;
    }


    public float Range => range;
    public float Angle => angle;
    public LayerMask TargetMask => targetMask;

    public Vector3 GetAttackOrigin()
    {
        return owner.position + Vector3.up;
    }

    public Vector3 GetAttackForward()
    {
        return owner.forward;
    }
}
