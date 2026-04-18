using System.Collections;
using System.Collections.Generic;
using Game.Penguin;
using UnityEngine;

public class IceCube : Jelly
{
    [SerializeField] protected Collider _coll;

    protected override void Start()
    {
        isAnimate = false;
    }

    public virtual void IgnoreCollider(Collider colliderTarget)
    {
        if (colliderTarget != null && _coll != null)
        {
            Physics.IgnoreCollision(_coll, colliderTarget);
        }
    }
}
