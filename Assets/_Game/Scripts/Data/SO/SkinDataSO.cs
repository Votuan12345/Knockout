using UnityEngine;

public abstract class SkinDataSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string id;
    
    [Header("Visual")]
    [SerializeField] private Sprite icon;
    [SerializeField] private Sprite background;

    [Header("Type")]
    [SerializeField] private SkinType type;
    
    [Header("Unlock")]
    [Tooltip("Number of ad views required to unlock. If 0, it's free.")]
    [SerializeField] private int adsToUnlock;
    [SerializeField] private bool canAdsUnlock = true;
    
    public string Id             => id;
    public Sprite Icon           => icon;
    public Sprite Background     => background;
    public int    AdsToUnlock    => adsToUnlock;
    public bool   IsFree         => adsToUnlock <= 0;
    public SkinType Type          => type;
    public bool   CanAdsUnlock => canAdsUnlock;
    
    #if UNITY_EDITOR
    public void OnSetUp(string id, Sprite icon, Sprite background, SkinType type)
    {
        this.id = id;
        this.icon = icon;
        this.background = background;
        this.type = type;
        
        UnityEditor.EditorUtility.SetDirty(this);
    }

    public void SetId(string id)
    {
        this.id = id;
    }
    #endif
}