
using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effect/Shrink", fileName = "ShrinkEffect")]
public class ShrinkSO : BoosterEffectSO
{
    [Header("Config")]
    [SerializeField] private float scaleMultiplier    = 0.5f;  // nhỏ hơn 50%
    [SerializeField] private float incomingMultiplier = 2f;    // bị đẩy x2
    
    private Tween _scaleTween;
    public override void Apply(BoosterContext context)
    {
        var player = context.Player;
        
        _scaleTween?.Kill();
        _scaleTween = player.transform.DOScale(player.ScaleOrigin * scaleMultiplier, 0.5f)
            .SetEase(Ease.InSine);
        
        player.SetIncomingForceMultiplier(incomingMultiplier);

        GameLogger.Log("[Shrink] Applied");
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        var player = context.Player;
        
        _scaleTween?.Kill();
        if (animated)
        {
            _scaleTween = player.transform.DOScale(player.ScaleOrigin, 0.5f)
                .SetEase(Ease.OutSine);
        }
        else
        {
            player.transform.localScale = player.ScaleOrigin;
        }
        
        player.SetIncomingForceMultiplier(1f);

        GameLogger.Log("[Shrink] Removed");
    }
}
