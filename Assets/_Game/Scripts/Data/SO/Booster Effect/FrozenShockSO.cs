using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Frozen Shock", fileName = "Frozen_ShockEffect")]
public class FrozenShockSO : BoosterEffectSO
{
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        var player = context.Player;
        player.EffectState.IsFreeze = true;
        player.EnterTweenMode();
        player.ApplyEffectVisuals();
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        context.Player.EffectState.IsFreeze = false;
        context.Player.ExitTweenMode();
        context.Player.ApplyEffectVisuals();
    }
}