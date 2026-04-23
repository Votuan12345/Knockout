using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Spinjitzu", fileName = "SpinjitzuEffect")]
public class SpinjitzuSO : BoosterEffectSO
{
    public float force;
    
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        context.Player.EffectState.IsSpinjitzu = true;
        context.Player.EffectState.SpinjitzuForce = force;
        context.Player.GetSpinjitzu.SetForce(force);
        context.Player.gameObject.layer = GameConst.InvisibleLayer;
        context.Player.ApplyEffectVisuals();
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        context.Player.EffectState.IsSpinjitzu = false;
        context.Player.EffectState.SpinjitzuForce = 0f;
        context.Player.gameObject.layer = GameConst.PlayerLayer;
        context.Player.ApplyEffectVisuals();
    }
}