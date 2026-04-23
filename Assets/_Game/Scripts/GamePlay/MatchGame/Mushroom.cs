using UnityEngine;

public class Mushroom : Jelly
{
    [SerializeField] private Collider _collider;

    public void IgnoreCollider(Collider targetCollider)
    {
        if (targetCollider != null && _collider != null && targetCollider != _collider)
        {
            Physics.IgnoreCollision(_collider, targetCollider);
        }
    }
}