using Game.Player;
using UnityEngine;

public abstract class PlayerAction : CharacterAction
{
    protected PlayerController player;

    protected PlayerAction(
        PlayerController player,
        CharacterActionController actionController,
        Animator animator)
        : base(player, actionController, animator)
    {
        this.player = player;
    }
}
