using UnityEngine;

namespace Game.Penguin
{
    public class PenguinCollision : MonoBehaviour
    {
//        private const float minImpact = 0.1f;

        private PenguinController _self;
        private Rigidbody _rb;

        private void Awake()
        {
            _self = GetComponent<PenguinController>();
        }

        private void Start()
        {
            _rb = _self.Rigidbody;
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.gameObject.TryGetComponent<PenguinController>(out var other)) return;
            
            if (_self.GetInstanceID() > other.GetInstanceID())
                return;
            
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_bodyCollide);
            
            if (_self.CompareTag(GameConst.PlayerTag))
            {
                other.RegisterHit(_self);
            }

            if (other.CompareTag(GameConst.PlayerTag))
            {
                _self.RegisterHit(other);
            }
            
            //float impact = collision.relativeVelocity.magnitude;
            // if (impact < minImpact) return;
            //
            // other.RegisterHit(_self);
            // _self.RegisterHit(other);
        }
    }
}