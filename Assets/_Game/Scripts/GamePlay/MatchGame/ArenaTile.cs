// =============================================
// ArenaTile.cs
// =============================================

using Sirenix.OdinInspector;
using UnityEngine;

public class ArenaTile : MonoBehaviour
{
    [SerializeField] private Renderer rend;
    [SerializeField] private Collider tileCollider;
    [SerializeField] private Color warningColor = Color.red;

    public Vector2Int TilePos;
    
    private Color _originalColor;
    private MaterialPropertyBlock _mpb;

    public bool IsActive { get; private set; } = true;
    public Vector3 WorldPosition => transform.position;

    private void Awake()
    {
        _mpb = new MaterialPropertyBlock();
        rend.GetPropertyBlock(_mpb);
        _originalColor = rend.sharedMaterial.color;
    }

    public void ShowWarning()
    {
        _mpb.SetColor("_Color", warningColor);
        rend.SetPropertyBlock(_mpb);
    }

    public void ResetWarning()
    {
        _mpb.SetColor("_Color", _originalColor);
        rend.SetPropertyBlock(_mpb);
    }

    public void Deactivate()
    {
        IsActive = false;
        tileCollider.enabled = false;  
        rend.enabled = false;
    }

    [Button("Find Ref")]
    public void FindRef()
    {
        rend = GetComponent<Renderer>();
        tileCollider = GetComponent<Collider>();
    }
}