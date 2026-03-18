using Game.Player;
using UnityEngine;

public class PlayerHitReaction : MonoBehaviour, IHitReceiver
{
    [SerializeField] private float damping = 10f;
    [SerializeField] private float hitGravity = -100f;
    [SerializeField] private float speedMultiplier = 0.5f;
    [SerializeField] private float stopThreshold = 0.05f;

    private PlayerController _player;

    private Vector3 _externalVelocity;
    private bool _active;
    
    public Vector3 ExternalVelocity => _externalVelocity;
    public bool Active => _active;
    
    public void Init(PlayerController player)
    {
        this._player = player;
    }

    public void ApplyHit(HitInfo hit)
    {
        if (_player.PlayerFsm.CurrentState == _player.PlayerFsm.HitState)
        {
            return;
        }
        
        var dir = hit.Direction;
        dir.y = 0f;
        dir.Normalize();
        
        _externalVelocity = dir * hit.Force * speedMultiplier;

        if (_player.Grounded)
        {
            _externalVelocity.y = 0f;
        }
        
        _active = true;
        _player.HitTaken(hit);
    }

    public Vector3 ConsumeDisplacement()
    {
        if (!_active) return Vector3.zero;

        _externalVelocity.y += hitGravity * Time.deltaTime;

        var adjustedDamping = damping * speedMultiplier;

        _externalVelocity = Vector3.Lerp(
            _externalVelocity,
            Vector3.zero,
            Time.deltaTime * adjustedDamping
        );

        CheckEndHit();
        
        return _externalVelocity * Time.deltaTime;
    }

    private bool CheckEndHit()
    {
        if (!_active) return false;
        
        var velocity = _externalVelocity;
        if(velocity.y < 0f) velocity.y = 0f;
        
        if (velocity.sqrMagnitude <= stopThreshold * stopThreshold)
        {
            EndHit();
            return true;
        }

        return false;
    }

    public bool IsNearlyStopped(float threshold)
    {
        var velocity = _externalVelocity;
        if(velocity.y < 0f) velocity.y = 0f;
        return _externalVelocity.sqrMagnitude <= threshold * threshold;
    }

    public void EndHit()
    {
        _active = false;
    }
}