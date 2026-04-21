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
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        var player = context.Player;
        
        // Set flag
        player.EffectState.IsInvincible = true;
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
        
        player.EffectState.IsInvincible = false;

        if(player.gameObject.layer != GameConst.PlayerLayer)
            player.gameObject.layer = GameConst.PlayerLayer;
        
        player.RestoreMaterials();

        GameLogger.Log("[Invisible] Removed");
    }

    // =============================================
    // Helpers
    // =============================================
}