[System.Serializable]
public class PenguinEffectState
{
    public bool IsInvincible   { get; set; } = false;
    public bool IsFreeze       { get; set; } = false;
    public bool IsSuperpowered { get; set; } = false;
    public float LaunchForce   { get; set; } = 0f;
    public bool IsAnchorReturn { get; set; } = false;
    public bool IsSuperCannon { get; set; } = false;

    public void Reset()
    {
        IsInvincible   = false;
        IsFreeze       = false;
        IsSuperpowered = false;
        IsAnchorReturn = false;
        IsSuperCannon = false;
        LaunchForce    = 0f;
    }
}