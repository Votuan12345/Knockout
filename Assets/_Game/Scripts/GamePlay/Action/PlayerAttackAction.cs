using Game.Player;
using UnityEngine;

public class PlayerAttackAction : PlayerAction
{
    public PlayerAttackAction(PlayerController player, PlayerActionController actionController, Animator animator) : base(player, actionController, animator)
    {
    }

    public override bool CanInterrupt => false;

    public override void OnEnter()
    {
        player.CanAttack = false;

        animator.SetBool(IsAttack, true);
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxAttack);
    }

    public override void OnExit()
    {
        animator.SetBool(IsAttack, false);
    }
}
