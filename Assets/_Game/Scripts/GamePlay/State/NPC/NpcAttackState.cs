using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcAttackState : NpcBaseState
{
    public NpcAttackState(NpcStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        npc.CanAttack = false;

        animator.SetBool(IsAttack, true);
    }

    public override void OnExit()
    {
        base.OnExit();
        animator.SetBool(IsAttack, false);
    }
}
