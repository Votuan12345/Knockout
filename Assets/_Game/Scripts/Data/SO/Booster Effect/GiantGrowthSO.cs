using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Giant Growth", fileName = "Giant_GrowthEffect")]
public class GiantGrowthEffectSO : BoosterEffectSO
{
    [Header("Config")]
    [SerializeField] private float scaleMultiplier      = 1.5f;  // to hơn 50%
    [SerializeField] private float outgoingMultiplier   = 1.5f;  // đẩy ra mạnh hơn 50%
    [SerializeField] private float incomingMultiplier   = 0.6f;  // khó bị đẩy hơn
    
    private Tween _scaleTween;
    
    public override void Apply(BoosterContext context)
    {
        var player = context.Player;
        
        _scaleTween?.Kill();
        _scaleTween = player.transform.DOScale(player.ScaleOrigin * scaleMultiplier, 0.5f)
            .SetEase(Ease.OutBack);
        
        player.SetOutgoingForceMultiplier(outgoingMultiplier);
        player.SetIncomingForceMultiplier(incomingMultiplier);

        GameLogger.Log("[GiantGrowth] Applied");
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        var player = context.Player;

        // Restore scale
        _scaleTween?.Kill();
        
        if (animated)
        {
            _scaleTween = player.transform.DOScale(player.ScaleOrigin, 0.5f)
                .SetEase(Ease.InSine);
        }
        else player.transform.localScale = player.ScaleOrigin;
        
        // Reset modifier
        player.SetOutgoingForceMultiplier(1f);
        player.SetIncomingForceMultiplier(1f);

        GameLogger.Log("[GiantGrowth] Removed");
    }
}