using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using Game.Penguin;

public class ArenaTile : MonoBehaviour
{
    [SerializeField] private Renderer rend;
    [SerializeField] private Collider tileCollider;
    [SerializeField] private Material warningMaterial;
    [SerializeField] private float sinkDistance = 2f; 
    
    public Vector2Int GridPos;

    private Material _originalMaterial;
    private Vector3 _originalScale;
    private Vector3 _originalPosition;

    public bool IsActive { get; private set; } = true;
    public bool IsWarning { get; private set; } = false;
    
    public Vector3 WorldPosition => transform.position;

    private void Awake()
    {
        _originalMaterial = rend.sharedMaterial;
        _originalScale = transform.localScale;
        _originalPosition = transform.position;
    }

    public void ShowWarning()
    {
        IsWarning = true;
        rend.sharedMaterial = warningMaterial;
    }

    public void ResetWarning()
    {
        IsWarning = false;
        if (rend.sharedMaterial != _originalMaterial)
            rend.sharedMaterial = _originalMaterial;
    }
    
    #region Deactivate
    public void Deactivate()
    {
        IsActive = false;
        tileCollider.enabled = false;
        rend.enabled = false;
    }

    public async UniTask DeactivateAnimated(float duration, CancellationToken token)
    {
        IsActive = false;
        tileCollider.enabled = false;
        
        await SinkDown(duration, token);
        // await UniTask.WhenAll(
        //     FadeOut(duration, token),
        //     SinkDown(duration, token)
        // );

        rend.enabled = false;
        transform.position   = _originalPosition;
        transform.localScale = _originalScale;
    }

    private async UniTask FadeOut(float duration, CancellationToken token)
    {
        var block = new MaterialPropertyBlock();
        float elapsed = 0f;
        
        rend.GetPropertyBlock(block);
        Color color = block.GetColor("_Color");
        if (color == default) color = Color.white;

        while (elapsed < duration)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            color.a = alpha;
            block.SetColor("_Color", color);
            rend.SetPropertyBlock(block);
        }
    }

    private async UniTask SinkDown(float duration, CancellationToken token)
    {
        float elapsed     = 0f;
        Vector3 startPos  = transform.position;
        Vector3 targetPos = startPos + Vector3.down * sinkDistance;

        while (elapsed < duration)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float ease = t * t * t;
            transform.position = Vector3.Lerp(startPos, targetPos, ease);
        }

        transform.position = targetPos;
    }

    #endregion
    #region Shrink
    public async UniTask ShrinkAndDeactivate(
        ShrinkEdge edge,
        float duration,
        float tileSize,
        ArenaTileGrid grid,
        IReadOnlyList<PenguinController> penguins,
        HashSet<PenguinController> pushedPenguins,
        CancellationToken token)
    {
        IsActive = false;
        ResetWarning();

        Vector3 targetScale = _originalScale;
        if (edge.HasFlag(ShrinkEdge.Left) || edge.HasFlag(ShrinkEdge.Right))
            targetScale.x = 0.01f;
        if (edge.HasFlag(ShrinkEdge.Top) || edge.HasFlag(ShrinkEdge.Bottom))
            targetScale.z = 0.01f;

        Vector3 targetPos = transform.position;
        float halfX = _originalScale.x * 0.5f;
        float halfZ = _originalScale.z * 0.5f;

        // move tile
        if (edge.HasFlag(ShrinkEdge.Left)) targetPos.x += halfX;
        if (edge.HasFlag(ShrinkEdge.Right)) targetPos.x -= halfX;
        if (edge.HasFlag(ShrinkEdge.Bottom)) targetPos.z += halfZ;
        if (edge.HasFlag(ShrinkEdge.Top)) targetPos.z -= halfZ;

        // push Penguin
        Vector3 pushOffset = Vector3.zero;
        if (edge.HasFlag(ShrinkEdge.Left)) pushOffset.x += tileSize;
        if (edge.HasFlag(ShrinkEdge.Right)) pushOffset.x -= tileSize;
        if (edge.HasFlag(ShrinkEdge.Bottom)) pushOffset.z += tileSize;
        if (edge.HasFlag(ShrinkEdge.Top)) pushOffset.z -= tileSize;

        // Find the penguin standing on this tile, not yet pushed over.
        foreach (var penguin in penguins)
        {
            if (penguin == null || !penguin.IsAlive) continue;
            if (pushedPenguins.Contains(penguin)) continue;

            Vector2Int penguinGrid = grid.WorldToGrid(penguin.Rigidbody.position);
            if (penguinGrid != GridPos) continue;

            pushedPenguins.Add(penguin);

            Vector3 penguinTarget = penguin.Rigidbody.position + pushOffset;
            penguinTarget.y = penguin.Rigidbody.position.y;

            PushPenguinSmooth(penguin, penguinTarget, duration, token);
        }

        // Animate tile
        var moveTween = transform.DOMove(targetPos, duration)
            .SetEase(Ease.InCubic).SetLink(gameObject);
        var scaleTween = transform.DOScale(targetScale, duration)
            .SetEase(Ease.InCubic).SetLink(gameObject);

        await UniTask.WhenAll(
            moveTween.ToUniTask(cancellationToken: token),
            scaleTween.ToUniTask(cancellationToken: token)
        );

        rend.enabled = false;
        tileCollider.enabled = false;
        transform.localScale = _originalScale;
        transform.position = WorldPosition;
    }

    private static void PushPenguinSmooth(
        PenguinController penguin,
        Vector3 targetPos,
        float duration,
        CancellationToken token)
    {
        // penguin.Rigidbody.isKinematic = true;
        // penguin.Rigidbody.useGravity  = false;
        
        penguin.EnterTweenMode();
        
        penguin.transform
            .DOMove(targetPos, duration)
            .SetEase(Ease.InCubic)
            .SetLink(penguin.gameObject)
            .OnKill(() =>
            {
                if (penguin == null) return;
                // penguin.Rigidbody.isKinematic = false;
                // penguin.Rigidbody.useGravity  = true;
                penguin.ExitTweenMode();
            })
            .OnComplete(() =>
            {
                // penguin.Rigidbody.isKinematic = false;
                // penguin.Rigidbody.useGravity  = true;
                penguin.ExitTweenMode();
            });

        // ✅ Handle token cancel → kill tween
        token.Register(() =>
        {
            if (penguin == null) return;
            DOTween.Kill(penguin.transform);
        });
    }
#endregion

    public void RestoreFromSnapshot(TileSnapshot snapshot)
    {
        DOTween.Kill(transform);

        // Restore transform
        if(transform.localScale != _originalScale) transform.localScale = _originalScale;
        if(transform.position != _originalPosition) transform.position   = _originalPosition;

        // Restore active state
        IsActive = snapshot.IsActive;
        if(tileCollider.enabled != snapshot.IsActive) tileCollider.enabled = snapshot.IsActive;
        if(rend.enabled != snapshot.IsActive) rend.enabled = snapshot.IsActive;

        // Restore warning state
        if (snapshot.IsWarning)
            ShowWarning();
        else
            ResetWarning();
    }
    
    public void Restart()
    {
        DOTween.Kill(transform);

        IsActive = true;
        if (!tileCollider.enabled) tileCollider.enabled = true;
        if (!rend.enabled) rend.enabled = true;
        if (transform.localScale != _originalScale)
            transform.localScale = _originalScale;
        if (transform.position != _originalPosition)
            transform.position = _originalPosition;

        ResetWarning();
    }

    [Button("Find Ref")]
    public void FindRef()
    {
        rend = GetComponent<Renderer>();
        tileCollider = GetComponent<Collider>();
    }

    [Button("Tile Size")]
    public float TileSize()
    {
        return tileCollider.bounds.size.x;
    }
}