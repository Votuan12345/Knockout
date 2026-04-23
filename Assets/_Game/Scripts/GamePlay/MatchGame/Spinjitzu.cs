using System;
using Game.Penguin;
using UnityEngine;

public class Spinjitzu : MonoBehaviour
{
    private Transform owner;
    private float force;
    
    public void Init(Transform owner)
    {
        this.owner = owner;
    }
    

    public void SetForce(float force)
    {
        this.force = force;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PenguinController>(out PenguinController target))
        {
            Vector3 dir = (target.transform.position - owner.transform.position);
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) dir = owner.transform.forward;
            dir.Normalize();

            target.Rigidbody.velocity = Vector3.zero;
            target.Rigidbody.AddForce(dir * force, ForceMode.Impulse);
        }
    }
}