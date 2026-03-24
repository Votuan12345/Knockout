using UnityEngine;

public static class GameConst
{
    public const string PlayerTag = "Player";
    public const string NPCTag = "Player";
    public const string WallTag = "Wall";
    
    public static readonly LayerMask PlatformLayerMask = 1 << 12;
}