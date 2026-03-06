using UnityEngine;

public struct PenguinAction
{
    public Vector3 Direction;
    public float Force;

    public PenguinAction(Vector3 dir, float force)
    {
        Direction = dir;
        Force = force;
    }
}