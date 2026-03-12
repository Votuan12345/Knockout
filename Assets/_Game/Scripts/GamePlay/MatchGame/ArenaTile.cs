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

    public void Deactivate()
    {
        IsActive = false;
        tileCollider.enabled = false;
        rend.enabled = false;
    }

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
        penguin.Rigidbody.isKinematic = true;
        penguin.Rigidbody.useGravity  = false;

        penguin.transform
            .DOMove(targetPos, duration)
            .SetEase(Ease.InCubic)
            .SetLink(penguin.gameObject)
            .OnKill(() =>
            {
                if (penguin == null) return;
                penguin.Rigidbody.isKinematic = false;
                penguin.Rigidbody.useGravity  = true;
            })
            .OnComplete(() =>
            {
                penguin.Rigidbody.isKinematic = false;
                penguin.Rigidbody.useGravity  = true;
            });

        // ✅ Handle token cancel → kill tween
        token.Register(() =>
        {
            if (penguin == null) return;
            DOTween.Kill(penguin.transform);
        });
    }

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