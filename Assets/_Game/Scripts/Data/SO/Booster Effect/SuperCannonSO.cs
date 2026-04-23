using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Super Cannon", fileName = "Super_CannonEffect")]
public class SuperCannonSO : BoosterEffectSO
{
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        context.Player.EffectState.IsSuperCannon = true;
        context.Player.ApplyEffectVisuals();
        context.Player.ShowArrow(false);
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        context.Player.EffectState.IsSuperCannon = false;
        context.Player.ApplyEffectVisuals();
    }
}