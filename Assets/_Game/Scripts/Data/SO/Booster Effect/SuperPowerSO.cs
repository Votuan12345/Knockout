using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Super Power", fileName = "Super_PowerEffect")]
public class SuperPowerSO : BoosterEffectSO
{
    public float launchForce;
    
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        context.Player.EffectState.IsSuperpowered = true;
        context.Player.EffectState.LaunchForce = launchForce;
        context.Player.ApplyEffectVisuals();
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        context.Player.EffectState.IsSuperpowered = false;
        context.Player.EffectState.LaunchForce = 0;
        context.Player.ApplyEffectVisuals();
    }
}