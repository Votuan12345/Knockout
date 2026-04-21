
using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Shrink", fileName = "ShrinkEffect")]
public class ShrinkSO : BoosterEffectSO
{
    [Header("Config")]
    [SerializeField] private float scaleMultiplier    = 0.5f;
    
    private Tween _scaleTween;
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        var player = context.Player;
        
        _scaleTween?.Kill();
        _scaleTween = player.transform.DOScale(player.ScaleOrigin * scaleMultiplier, 0.5f)
            .SetEase(Ease.InSine);
        
        player.SetSizeMultiplier(scaleMultiplier);

        GameLogger.Log("[Shrink] Applied");
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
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
        
        player.ResetSize();

        GameLogger.Log("[Shrink] Removed");
    }
}
