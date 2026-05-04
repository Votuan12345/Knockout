[System.Serializable]
public class PenguinEffectState
{
    public bool IsGiantGrowth {get; set;} = false;
    public bool IsInvincible   { get; set; } = false;
    public bool IsFreeze       { get; set; } = false;
    public bool IsSuperpowered { get; set; } = false;
    public float LaunchForce   { get; set; } = 0f;
    public bool IsAnchorReturn { get; set; } = false;
    public bool IsSuperCannon { get; set; } = false;
    public bool IsSpinjitzu { get; set; } = false;
    public float SpinjitzuForce { get; set; } = 0f;
    public bool IsMushroom {get; set;} = false;
    public bool IsCloningTechnique { get; set; } = false;
    
    public void Reset()
    {
        IsInvincible   = false;
        IsFreeze       = false;
        IsSuperpowered = false;
        IsAnchorReturn = false;
        IsSuperCannon = false;
        IsSpinjitzu = false;
        IsGiantGrowth = false;
        LaunchForce    = 0f;
        SpinjitzuForce = 0f;
        IsMushroom = false;
        IsCloningTechnique = false;
    }
}