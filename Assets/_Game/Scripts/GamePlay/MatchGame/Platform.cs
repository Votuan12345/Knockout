using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using Game.Penguin;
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
    // Animation: Scale + Penguin Move (Map Băng)
    // =============================================
    
    public async UniTask DeactivateScaleMove(
        Vector3 targetScale,
        Vector3 targetPos,
        float   duration,
        IReadOnlyList<PenguinController> penguins,
        HashSet<PenguinController> pushedPenguins,
        LayerMask platformLayer,
        CancellationToken token)
    {
        IsActive                 = false;
        ResetWarning();

        // Push penguin đứng trên platform này
        PushPenguinsOnThisPlatform(penguins, pushedPenguins, targetPos, duration, platformLayer, token);

        await transform.DOScale(targetScale, duration)
                .SetEase(Ease.InCubic)
                .SetUpdate(true)
                .ToUniTask(cancellationToken: token);

        platformCollider.enabled = false;
        platformRenderer.enabled = false;
        transform.localScale     = _originalScale;
        transform.position       = _originalPosition;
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

    private void PushPenguinsOnThisPlatform(
        IReadOnlyList<PenguinController> penguins,
        HashSet<PenguinController>       pushedPenguins,
        Vector3                          pushTarget,
        float                            duration,
        LayerMask                        platformLayer,
        CancellationToken                token)
    {
        foreach (var penguin in penguins)
        {
            if (penguin == null || !penguin.IsAlive || !penguin.gameObject.activeSelf)    continue;
            if (pushedPenguins.Contains(penguin))  continue;
            if (!IsOnThisPlatform(penguin, platformLayer))  continue;

            pushedPenguins.Add(penguin);
            
            Vector3 pushDir    = (pushTarget - penguin.Rigidbody.position).normalized;
            Vector3 targetPos  = penguin.Rigidbody.position + pushDir * 2f;
            targetPos.y        = penguin.Rigidbody.position.y;

            PushPenguinSmooth(penguin, targetPos, duration, token).Forget();
        }
    }

    private bool IsOnThisPlatform(PenguinController penguin, LayerMask platformLayer)
    {
        Vector3 origin = penguin.Rigidbody.position + Vector3.up * 0.5f;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 1f, platformLayer))
            return hit.collider == platformCollider;

        return false;
    }

    private static async UniTaskVoid PushPenguinSmooth(
        PenguinController penguin,
        Vector3           targetPos,
        float             duration,
        CancellationToken token)
    {
        penguin.Rigidbody.isKinematic = true;
        penguin.Rigidbody.useGravity  = false;

        await penguin.transform
            .DOMove(targetPos, duration)
            .SetEase(Ease.InCubic)
            .SetUpdate(true)
            .OnKill(() =>
            {
                if (penguin == null) return;
                penguin.Rigidbody.isKinematic = false;
                penguin.Rigidbody.useGravity  = true;
            })
            .ToUniTask(cancellationToken: token);

        penguin.Rigidbody.isKinematic = false;
        penguin.Rigidbody.useGravity  = true;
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
        };
    }

    public void RestoreFromSnapshot(PlatformSnapshot snapshot)
    {
        DOTween.Kill(transform);

        transform.localScale = _originalScale;
        transform.position   = _originalPosition;

        IsActive = snapshot.IsActive;
        platformCollider.enabled = snapshot.IsActive;
        platformRenderer.enabled = snapshot.IsActive;

        if (snapshot.IsWarning) ShowWarning();
        else                    ResetWarning();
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
}

public struct PlatformSnapshot
{
    public bool IsActive;
    public bool IsWarning;
}