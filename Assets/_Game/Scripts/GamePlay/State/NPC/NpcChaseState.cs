using UnityEngine;

public class NpcChaseState : NpcBaseState
{
    protected const float repathInterval = 0.3f;
    protected float repathTimer;

    protected const float totalTime = 2.5f;
    protected float totalTimer = 0f;
    
    protected Transform target;
    
    public NpcChaseState(NpcStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        animator.SetBool(IsMove, true);
        repathTimer = 0f;
        totalTimer = 0f;
        
        target = npc.GetTarget();

        if (target == null)
        {
            sm.ChangeState(sm.IdleState);
        }
        else if(agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
            agent.isStopped = false;
        } 
    }

    public override void OnUpdate()
    {
        totalTimer += Time.deltaTime;
        repathTimer += Time.deltaTime;
        
        if (totalTimer >= totalTime)
        {
            sm.ChangeState(sm.IdleState);
            return;
        }

        if (target == null)
        {
            sm.ChangeState(sm.IdleState);
            return;
        }
        
        if (!target.gameObject.activeSelf)
        {
            sm.ChangeState(sm.IdleState);
            return;
        }

        if (repathTimer >= repathInterval)
        {
            repathTimer = 0f;
            agent.SetDestination(target.position);
        }

        if (npc.CheckAttack())
        {
            sm.ChangeState(sm.AttackState);
        }
    }

    public override void OnExit()
    {
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
        
        agent.velocity = Vector3.zero;
        animator.SetBool(IsMove, false);
    }
}