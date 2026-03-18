using UnityEngine;

public class NpcHitReaction : MonoBehaviour, IHitReceiver
{
    [SerializeField] private float damping = 10f;
    [SerializeField] private float stopThreshold = 0.05f;
    [SerializeField] private float maxHitSpeed = 6f;
    [SerializeField] private float speedMultiplier = 0.5f;
    [SerializeField] private float hitGravity = -50f;
    
    private Rigidbody rb;
    private NpcController npc;
    private Vector3 _velocity;
    private bool active;

    public bool IsActive => active;
    
    public void Init(NpcController npc, Rigidbody rb)
    {
        this.npc = npc;
        this.rb = rb;
    }

    public void ApplyHit(HitInfo hit)
    {
        if(npc.FSM.CurrentState == npc.FSM.HitState)
        {
            return;
        }
        
        if(hit.Actor != null)
        {
            if (hit.Actor.IsPlayer)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxHit);
            }
        }
        
        var dir = hit.Direction;
        dir.y = 0f;
        dir.Normalize();

        //velocity = dir * hit.HorizontalForce;
        _velocity = dir * hit.Force * speedMultiplier;
        active = true;

        npc.HitTaken(hit);
    }

    public void Tick()
    {
        if (!active) return;

        var adjustedDamping = damping * speedMultiplier;
        
        _velocity = Vector3.Lerp(
            _velocity,
            Vector3.zero,
            Time.deltaTime * adjustedDamping
        );
        
        _velocity.y = 0;
        
        Vector3 displacement = _velocity * Time.deltaTime;

        rb.MovePosition(rb.position + displacement);

        if (_velocity.sqrMagnitude <= stopThreshold * stopThreshold || npc.transform.position.y < 0f)
        {
            EndHit();
        }
    }

    public bool IsNearlyStopped(float threshold)
    {
        return _velocity.sqrMagnitude <= threshold * threshold || npc.transform.position.y < 0f;
    }

    public void EndHit()
    {
        active = false;
        _velocity = Vector3.zero;
    }
}
