using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Collider   platformCollider;
    [SerializeField] private Renderer   platformRenderer;

    [Header("Shrink Config")]
    [SerializeField] private int        shrinkGroup = 0;
    [SerializeField] private float      sinkDistance = 8f;
    [SerializeField] private Material   warningMaterial;

    private Material  _originalMaterial;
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
        _originalMaterial = platformRenderer.sharedMaterial;
    }

    // =============================================
    // Warning
    // =============================================

    public void ShowWarning()
    {
        IsWarning = true;
        if (warningMaterial != null)
            platformRenderer.sharedMaterial = warningMaterial;
    }

    public void ResetWarning()
    {
        IsWarning = false;
        platformRenderer.sharedMaterial = _originalMaterial;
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
    // Animation: Scale + Move (Map Băng)
    // =============================================

    public async UniTask DeactivateScaleMove(
        Vector3 targetScale,
        Vector3 targetPos,
        float   duration,
        CancellationToken token)
    {
        IsActive                 = false;
        ResetWarning();

        await UniTask.WhenAll(
            transform.DOScale(targetScale, duration)
                .SetEase(Ease.InCubic)
                .SetUpdate(true)
                .ToUniTask(cancellationToken: token),
            transform.DOMove(targetPos, duration)
                .SetEase(Ease.InCubic)
                .SetUpdate(true)
                .ToUniTask(cancellationToken: token)
        );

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