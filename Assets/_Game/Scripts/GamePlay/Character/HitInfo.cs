using UnityEngine;

[System.Serializable]
public struct HitInfo
{
    public Vector3 Direction;
    public float Force;
    public ICharacterActor Actor;

    public HitInfo(Vector3 dir, float force, ICharacterActor actor)
    {
        Direction = dir;
        Force = force;
        Actor = actor;
    }
}