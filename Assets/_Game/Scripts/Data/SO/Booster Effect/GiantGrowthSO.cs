using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Giant Growth", fileName = "Giant_GrowthEffect")]
public class GiantGrowthEffectSO : BoosterEffectSO
{
    [Header("Config")]
    [SerializeField] private float scaleMultiplier      = 1.5f; 
    
    private Tween _scaleTween;
    
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        var player = context.Player;
        
        _scaleTween?.Kill();
        _scaleTween = player.transform.DOScale(player.ScaleOrigin * scaleMultiplier, 0.5f)
            .SetEase(Ease.OutBack);
        
        player.SetSizeMultiplier(scaleMultiplier);

        GameLogger.Log("[GiantGrowth] Applied");
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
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
        player.ResetSize();

        GameLogger.Log("[GiantGrowth] Removed");
    }
}