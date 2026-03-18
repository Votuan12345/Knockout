using UnityEngine;
using UnityEngine.AI;

public class NpcStateMachine : StateMachine
{
    public readonly NpcIdleState IdleState;
    public readonly NpcMoveState MoveState;
    public readonly NpcHitState HitState;
    public readonly NpcAttackState AttackState;
    public readonly NpcChaseState NpcChaseState;

    public readonly NpcController npc;
    public readonly Animator animator;
    public readonly NavMeshAgent agent;
    
    public Vector3 TargetPosition { get; set; }
    
    public NpcStateMachine(NpcController npc, Animator animator, NavMeshAgent agent)
    {
        this.npc = npc;
        this.animator = animator;
        this.agent = agent;
        
        IdleState = new NpcIdleState(this);
        MoveState = new NpcMoveState(this);
        HitState = new NpcHitState(this);
        AttackState = new NpcAttackState(this);
        NpcChaseState = new NpcChaseState(this);
    }
}
