using UnityEngine;
using UnityEngine.AI;

public class NpcIdleState : NpcBaseState
{
    private float _idleTimer;
    private float _idleDuration;
    private float _minIdleTime = 1f;
    private float _maxIdleTime = 2.5f;
    private float _wanderRadius = 9f;
    
    public NpcIdleState(NpcStateMachine sm) : base(sm) { }
    
    public override void OnEnter()
    {
        animator.SetBool(IsMove, false);
        animator.SetBool(IsHit, false);
        _idleTimer = 0f;
        _idleDuration = Random.Range(_minIdleTime, _maxIdleTime);

        if (agent != null && agent.isOnNavMesh)
        {
            agent.ResetPath();      
            agent.velocity = Vector3.zero;
            agent.isStopped = true;
        }
        
        float randomChaseState = UnityEngine.Random.Range(0f, 1f);

        if (randomChaseState < 0.15f)
        {
            sm.ChangeState(sm.NpcChaseState);
        }
    }

    public override void OnUpdate()
    {
        _idleTimer += Time.deltaTime;

        if (_idleTimer >= _idleDuration)
        {
            if (TryGetRandomNavMeshPosition(out Vector3 newTarget))
            {
                sm.TargetPosition = newTarget;
                sm.ChangeState(sm.MoveState);
            }
            else
            {
                _idleTimer = 0f;
            }
        }
    }

    private bool TryGetRandomNavMeshPosition(out Vector3 result)
    {
        Vector3 randomDirection = Random.insideUnitSphere * _wanderRadius;
        randomDirection += npc.transform.position;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, _wanderRadius, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }

        result = Vector3.zero;
        return false;
    }
}