using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Frozen Shock", fileName = "Frozen_ShockEffect")]
public class FrozenShockSO : BoosterEffectSO
{
    public override void Apply(BoosterContext context)
    {
        var player = context.Player;
        player.SetFreeze(true);
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        context.Player.SetFreeze(false);
    }
}