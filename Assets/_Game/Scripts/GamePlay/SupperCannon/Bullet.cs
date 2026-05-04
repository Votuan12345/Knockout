using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float gravityScale = 0.3f;
    [SerializeField] private float rotateSpeed = 10f;
    
    public event Action<Bullet> OnStop;
    public event Action<Bullet, Vector3, PenguinController> OnHit;
    
    private bool isGravity = false;
    private bool isStoped = false;
    private bool isPlaySfx = false;

    private CancellationTokenSource _cts;
    
    public void AddForce(Vector3 force)
    {
        isStoped = false;
        isPlaySfx = false;
        isGravity = false;
        
        if (rb == null)
        {
            Stop();
            return;
        }

        rb.AddForce(force, ForceMode.Impulse);
        DelayGravity().Forget();
    }
    
    private void FixedUpdate()
    {
        if (isStoped || rb == null || !isGravity) return;

        rb.AddForce(Physics.gravity * gravityScale, ForceMode.Acceleration);
        
        if (rb.velocity.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(rb.velocity);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotateSpeed * Time.fixedDeltaTime
            );
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (isStoped) return;
        
        PlaySound();
        Stop();
        
        Vector3 hitPos = other.contacts[0].point;
        OnHit?.Invoke(this, hitPos, other.gameObject.GetComponent<PenguinController>());
        OnHit = null;
    }

    public void Stop()
    {
        if (isStoped) return;
        isStoped = true;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.identity;
        
        StopTask();
        
        OnStop?.Invoke(this);

        // Destroy action
        OnStop = null;
    }

    private void PlaySound()
    {
        if (isPlaySfx) return;
        isPlaySfx = true;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_GrenadeExplosion);
    }
    
    private async UniTaskVoid DelayGravity()
    {
        if (isStoped) return;

        if (_cts != null) StopTask();
        
        _cts = new CancellationTokenSource();
        
        await UniTask.Delay(TimeSpan.FromSeconds(0.5f), cancellationToken: _cts.Token);
        isGravity = true;
    }
    
    private void StopTask()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
    }
}