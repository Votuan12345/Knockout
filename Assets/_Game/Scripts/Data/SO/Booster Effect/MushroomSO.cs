using UnityEngine;
using DG.Tweening;


[CreateAssetMenu(menuName = "Game/Booster/Effects/Mushroom", fileName = "MushroomEffect")]
public class MushroomSO : BoosterEffectSO
{
    private Tween effectTween;
    
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        var mushroom = context.Player.GetMushroom;
        
        context.Player.EffectState.IsMushroom = true;
        mushroom.transform.position = context.Player.transform.position;
        mushroom.transform.localScale = Vector3.one * 0.01f;
        context.Player.ApplyEffectVisuals();
        
        effectTween?.Kill();
        effectTween = mushroom.transform.DOScale(Vector3.one, 0.4f)
            .SetEase(Ease.OutBack);
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        context.Player.EffectState.IsMushroom = false;
        var mushroom = context.Player.GetMushroom;
        
        effectTween?.Kill();
        if (animated)
        {
            effectTween = mushroom.transform.DOScale(Vector3.one * 0.01f, 0.4f)
                .SetEase(Ease.InSine)
                .OnComplete(() => context.Player.ApplyEffectVisuals());
        }
        else
        {
            context.Player.ApplyEffectVisuals();
        }
    }
}