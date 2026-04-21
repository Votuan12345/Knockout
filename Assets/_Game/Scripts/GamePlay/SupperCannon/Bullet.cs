using System;
using Game.Penguin;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    
    public event Action<Bullet> OnStop;
    private bool isStoped = false;
    
    public void AddForce(Vector3 force)
    {
        isStoped = false;
        
        if (rb == null)
        {
            Stop();
            return;
        }
        
        rb.AddForce(force, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.TryGetComponent<PenguinController>(out var penguinController))
        {
            Stop();
        }
    }

    public void Stop()
    {
        if (isStoped) return;
        isStoped = true;
        
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        OnStop?.Invoke(this);
        
        // Destroy action
        OnStop = null;
    }
}