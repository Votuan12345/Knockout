using UnityEngine;
using UnityEngine.AI;

public abstract class NpcBaseState : IState
{
    protected NpcStateMachine sm;
    protected NpcController npc;
    protected Animator animator;
    protected NavMeshAgent agent;
    
    protected static readonly int IsMove = Animator.StringToHash("IsMove");
    protected static readonly int IsAttack = Animator.StringToHash("IsAttack");
    protected static readonly int IsHit = Animator.StringToHash("IsHit");

    protected NpcBaseState(NpcStateMachine sm)
    {
        this.sm = sm;
        npc = sm.npc;
        animator = sm.animator;
        agent = sm.agent;
    }

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnExit() { }
    public virtual void OnFixedUpdate() { }
    public virtual void OnView() { }
}
