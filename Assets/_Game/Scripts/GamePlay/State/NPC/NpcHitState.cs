using UnityEngine;

public class NpcHitState : NpcBaseState
{
    private const float StopThreshold = 0.05f;
    private bool _isEndHit;

    public NpcHitState(NpcStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        _isEndHit = false;

        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }
        
        agent.updatePosition = false;
        agent.updateRotation = false;
        
        animator.SetBool(IsAttack, false);
        animator.SetBool(IsMove, false);
        animator.SetBool(IsHit, true);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public override void OnUpdate()
    {
        if (_isEndHit) return;

        npc.HitReaction.Tick();

        bool shouldEnd = !npc.HitReaction.IsActive ||
                          npc.HitReaction.IsNearlyStopped(StopThreshold);

        if (shouldEnd)
        {
            _isEndHit = true;
            npc.EndHit();
        }
    }

    public override void OnExit()
    {
        animator.SetBool(IsHit, false);
        
        agent.Warp(npc.transform.position);
        agent.updatePosition = true;
        agent.updateRotation = true;
        
        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
        }
    }
}
