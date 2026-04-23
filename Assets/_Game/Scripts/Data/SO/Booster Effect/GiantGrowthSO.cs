using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Giant Growth", fileName = "Giant_GrowthEffect")]
public class GiantGrowthEffectSO : BoosterEffectSO
{
    [Header("Config")] 
    [SerializeField] private float scaleMultiplier = 2f;
    [SerializeField] private float cameraDistanceMult = 1.5f; 
    [SerializeField] private float tweenDuration = 0.5f;

    private Tween _scaleTween;

    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);

        var player = context.Player;

        _scaleTween?.Kill();
        _scaleTween = player.transform.DOScale(player.ScaleOrigin * scaleMultiplier, 0.5f)
            .SetEase(Ease.OutBack);
        
        var follow = GameplayManager.Instance.PenguinFollow;
        float target = follow.CameraDistance * cameraDistanceMult;
        GameplayManager.Instance.TweenCameraDistance(target, tweenDuration);
        
        player.SetSizeMultiplier(scaleMultiplier);
        player.EffectState.IsGiantGrowth = true;
        player.ApplyEffectVisuals();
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
            _scaleTween = player.transform
                .DOScale(player.ScaleOrigin, tweenDuration)
                .SetEase(Ease.InSine);
            
            GameplayManager.Instance.ResetCameraDistance(tweenDuration);
        }
        else
        {
            player.transform.localScale = player.ScaleOrigin;
            GameplayManager.Instance.ResetCameraDistance(0);
        }
        
        // Reset modifier
        player.ResetSize();
        player.EffectState.IsGiantGrowth = false;
        player.ApplyEffectVisuals();

        GameLogger.Log("[GiantGrowth] Removed");
    }
}