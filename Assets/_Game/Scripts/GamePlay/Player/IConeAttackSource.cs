using UnityEngine;

public interface IConeAttackSource
{
    float Range { get; }
    float Angle { get; }
    LayerMask TargetMask { get; }
    Vector3 GetAttackOrigin();
    Vector3 GetAttackForward();
}
