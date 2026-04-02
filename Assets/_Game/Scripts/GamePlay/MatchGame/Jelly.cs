using System;
using DG.Tweening;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;

public class Jelly : MonoBehaviour
{
    private const float mutiForce = 2.0f;
    private const float maxForce = 20f;
    
    private Tween bounceTween;
    private Vector3 _originalScale;
    
    public Vector3 OriginalScale => _originalScale;
    
    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.TryGetComponent<PenguinController>(out var penguin)) return;
        if (!penguin.IsAlive) return;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_bodyCollide);
        Bounce(penguin, collision);
    }

    private void Bounce(PenguinController penguin, Collision collision)
    {
        var rb = penguin.Rigidbody;

        Vector3 incomingVelocity = rb.velocity;
        incomingVelocity.y = 0f;

        float speed = incomingVelocity.magnitude;
        if (speed < 0.12f) return;

        Vector3 bounceDir = (rb.position - transform.position);
        bounceDir.y = 0f;
        bounceDir.Normalize();

        rb.velocity = Vector3.zero;

        var force = Mathf.Clamp(mutiForce * speed, 1f, maxForce);
        
        rb.AddForce(force * bounceDir, ForceMode.Impulse);

        BounceAnimation();
    }

    [Button("Test Animation")]
    private void BounceAnimation()
    {
        bounceTween?.Kill();
        
        transform.localScale = _originalScale;

        bounceTween = transform
            .DOPunchScale(new Vector3(8f, -6f, 8f), 0.4f, 5, 0.5f)
            .SetLink(gameObject);
    }

    private void OnDisable()
    {
        bounceTween?.Kill();
    }
}