using UnityEngine;
using UnityEngine.AI;

public class NpcMoveState : NpcBaseState
{
    private Vector3 _targetPosition;
    private float _stoppingDistance = 0.5f;

    public NpcMoveState(NpcStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        animator.SetBool(IsMove, true);
        _targetPosition = npc.FSM.TargetPosition;

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(_targetPosition);
            agent.isStopped = false;
        }
    }

    public override void OnUpdate()
    { 
        if (sm.agent.pathPending) return;
        
        if (agent.remainingDistance <= _stoppingDistance)
        {
            sm.ChangeState(sm.IdleState);
        }
    }

    public override void OnExit()
    {
        animator.SetBool(IsMove, false);
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
        agent.velocity = Vector3.zero;
    }
}