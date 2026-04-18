using Game.Penguin;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Invisible", fileName = "InvisibleEffect")]
public class InvisibleEffectSO : BoosterEffectSO
{
    [Header("Config")]
    [SerializeField] private float invisibleOpacity = 0.2f;
    [SerializeField] private string penguinLayerName        = "Penguin";
    [SerializeField] private string invisibleLayerName      = "PenguinInvisible";
    
    public override void Apply(BoosterContext context)
    {
        var player = context.Player;
        
        // Set flag
        player.SetInvincible(true);
        player.gameObject.layer = GameConst.InvisibleLayer;
        player.ApplyFade();

        GameLogger.Log("[Invisible] Applied");
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        var player = context.Player;
        
        player.SetInvincible(false);

        if(player.gameObject.layer != GameConst.PlayerLayer)
            player.gameObject.layer = GameConst.PlayerLayer;
        
        player.RestoreMaterials();

        GameLogger.Log("[Invisible] Removed");
    }

    // =============================================
    // Helpers
    // =============================================
}