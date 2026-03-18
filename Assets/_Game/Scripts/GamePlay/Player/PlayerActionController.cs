using Game.Player;
using UnityEngine;

public class PlayerActionController : CharacterActionController
{
    public readonly PlayerAttackAction attackAction;

    private PlayerController player;

    public PlayerActionController(PlayerController player, Animator animator)
        : base(player)
    {
        this.player = player;

        attackAction = new PlayerAttackAction(player, this, animator);
    }
}
