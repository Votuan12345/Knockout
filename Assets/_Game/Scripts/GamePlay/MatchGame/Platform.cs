using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Collider   platformCollider;
    [SerializeField] private Renderer   platformRenderer;

    [Header("Shrink Config")]
    [SerializeField] private int        shrinkGroup = 0;
    [SerializeField] private float      sinkDistance = 8f;
    [SerializeField] private Material[]   warningMaterials;

    private Material[]  _originalMaterials;
    private Vector3   _originalPosition;
    private Vector3   _originalScale;
    private Vector3 _originalSize;
    private Vector3 _originalCenter;
    
    public event Action<Platform, PlatformSnapshot>  OnRestoreFromSnapshot;
    
    public Bounds GetCurrentBounds() => platformCollider.bounds;
    public int   ShrinkGroup => shrinkGroup;
    public bool  IsActive    { get; private set; } = true;
    public bool  IsWarning   { get; private set; } = false;

    // =============================================
    // Init
    // =============================================

    private void Awake()
    {
        _originalPosition = transform.position;
        _originalScale    = transform.localScale;
        _originalMaterials = platformRenderer.sharedMaterials;
        _originalSize   = platformCollider.bounds.size;
        _originalCenter = platformCollider.bounds.center;
    }

    // =============================================
    // Warning
    // =============================================

    public void ShowWarning()
    {
        IsWarning = true;
        if (warningMaterials != null && warningMaterials.Length > 0)
            platformRenderer.sharedMaterials = warningMaterials;
    }

    public void ResetWarning()
    {
        IsWarning = false;
        platformRenderer.sharedMaterials = _originalMaterials;
    }

    // =============================================
    // Deactivate instant
    // =============================================

    public void Deactivate()
    {
        IsActive                  = false;
        platformCollider.enabled  = false;
        platformRenderer.enabled  = false;
    }

    // =============================================
    // Animation: Scale + Penguin Move (Map Scale: Ice,...)
    // =============================================
    public async UniTask ShrinkScale(
        Vector3                          targetScale,
        float                            duration,
        IReadOnlyList<PenguinController> penguins,
        HashSet<PenguinController>       pushedPenguins,
        CancellationToken                token)
    {
        ResetWarning();
        
        // Push penguin trước khi scale
        PushPenguinsOnEdge(penguins, pushedPenguins, targetScale, duration, token);
        
        await transform
            .DOScale(targetScale, duration)
            .SetEase(Ease.InSine)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);
    }

    // =============================================
    // Animation: Sink Down (Map Hỏa)
    // =============================================

    public async UniTask DeactivateSink(float duration, CancellationToken token)
    {
        IsActive                 = false;
        ResetWarning();

        Vector3 targetPos = _originalPosition + Vector3.down * sinkDistance;

        await transform
            .DOMove(targetPos, duration)
            .SetEase(Ease.InCubic)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);

        platformCollider.enabled = false;
        platformRenderer.enabled = false;
        transform.position       = _originalPosition;
    }

    // =============================================
    // Animation: Penguin on platform
    // =============================================
    
    private void PushPenguinsOnEdge(
        IReadOnlyList<PenguinController> penguins,
        HashSet<PenguinController>       pushedPenguins,
        Vector3                          targetScale,
        float                            duration,
        CancellationToken                token)
    {
        float   margin     = 0.3f;
        Vector3 center     = _originalCenter; 
        Vector3 targetSize = GetTargetSize(targetScale);

        float newMinX = center.x - targetSize.x * 0.5f;
        float newMaxX = center.x + targetSize.x * 0.5f;
        // float newMinZ = center.z - targetSize.z * 0.5f;
        // float newMaxZ = center.z + targetSize.z * 0.5f;

        float newMaxZ = newMaxX;
        float newMinZ = newMinX;
        
        foreach (var penguin in penguins)
        {
            if (penguin == null || !penguin.IsAlive || !penguin.gameObject.activeSelf) continue;
            if (pushedPenguins.Contains(penguin)) continue;

            Vector3 pos = penguin.Rigidbody.position;

            bool outsideX = pos.x < newMinX || pos.x > newMaxX;
            bool outsideZ = pos.z < newMinZ || pos.z > newMaxZ;

            if (!outsideX && !outsideZ) continue;

            pushedPenguins.Add(penguin);

            Vector3 targetPos = new Vector3(
                Mathf.Clamp(pos.x, newMinX + margin, newMaxX - margin),
                pos.y,
                Mathf.Clamp(pos.z, newMinZ + margin, newMaxZ - margin)
            );

            PushPenguinSmooth(penguin, targetPos, duration, token).Forget();
        }
    }

    private static async UniTaskVoid PushPenguinSmooth(
        PenguinController penguin,
        Vector3           targetPos,
        float             duration,
        CancellationToken token)
    {
        penguin.Rigidbody.isKinematic = true;
        penguin.Rigidbody.useGravity  = false;
        
        penguin.Rigidbody.position = penguin.transform.position;
        penguin.Rigidbody.rotation = penguin.transform.rotation;
        Physics.SyncTransforms();
        
        await UniTask.Yield(PlayerLoopTiming.FixedUpdate, token);
        
        await penguin.transform
            .DOMove(targetPos, duration)
            .SetEase(Ease.InSine)
            .SetUpdate(true)
            .OnKill(() =>
            {
                if (penguin == null) return;
                penguin.Rigidbody.position    = penguin.transform.position;
                penguin.Rigidbody.velocity    = Vector3.zero;
                penguin.Rigidbody.isKinematic = false;
                penguin.Rigidbody.useGravity  = true;
                Physics.SyncTransforms();

            })
            .ToUniTask(cancellationToken: token);

        penguin.Rigidbody.position    = penguin.transform.position;
        penguin.Rigidbody.velocity    = Vector3.zero;
        penguin.Rigidbody.isKinematic = false;
        penguin.Rigidbody.useGravity  = true;
        Physics.SyncTransforms();
    }
    
    // =============================================
    // Snapshot / Restore
    // =============================================

    public PlatformSnapshot TakeSnapshot()
    {
        return new PlatformSnapshot
        {
            IsActive  = IsActive,
            IsWarning = IsWarning,
            Scale = transform.localScale
        };
    }

    public void RestoreFromSnapshot(PlatformSnapshot snapshot)
    {
        DOTween.Kill(transform);

        transform.localScale = snapshot.Scale;
        transform.position   = _originalPosition;
        
        IsActive = snapshot.IsActive;
        platformCollider.enabled = snapshot.IsActive;
        platformRenderer.enabled = snapshot.IsActive;

        if (snapshot.IsWarning) ShowWarning();
        else                    ResetWarning();
        
        OnRestoreFromSnapshot?.Invoke(this, snapshot);
    }

    // =============================================
    // Restart
    // =============================================

    public void Restart()
    {
        DOTween.Kill(transform);

        IsActive                 = true;
        platformCollider.enabled = true;
        platformRenderer.enabled = true;
        transform.localScale     = _originalScale;
        transform.position       = _originalPosition;

        ResetWarning();
    }
    
    // Size
    private Vector3 GetCurrentSize()
    {
        Vector3 ratio = new Vector3(
            transform.localScale.x / _originalScale.x,
            transform.localScale.y / _originalScale.y,
            transform.localScale.z / _originalScale.z
        );
        return Vector3.Scale(_originalSize, ratio);
    }
    
    private Vector3 GetTargetSize(Vector3 targetScale)
    {
        Vector3 ratio = new Vector3(
            targetScale.x / _originalScale.x,
            targetScale.y / _originalScale.y,
            targetScale.z / _originalScale.z
        );
        return Vector3.Scale(_originalSize, ratio);
    }
    
    #if UNITY_EDITOR
    [Button("Find Ref")]
    private void FindRef()
    {
        platformCollider = GetComponent<Collider>();
        platformRenderer = GetComponent<MeshRenderer>();
    }
    #endif
}

public struct PlatformSnapshot
{
    public bool IsActive;
    public bool IsWarning;
    public Vector3 Scale;
}