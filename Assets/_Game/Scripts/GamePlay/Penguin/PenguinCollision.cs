using Cysharp.Threading.Tasks;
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
            
            // Booster Invisible
            if (_self.IsInvincible || other.IsInvincible) return;
            
            if (_self.GetInstanceID() > other.GetInstanceID())
                return;
            
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_bodyCollide);

            if (collision.contacts.Length > 0)
            {
                ContactPoint contact = collision.contacts[0];
                Vector3 hitPoint = contact.point;
                
                GameplayManager.Instance.ShowHitEffect(hitPoint, 0.1f).Forget();
                
                //ApplyCollisionForce(_self, other, contact);
            }
            
            if (_self.CompareTag(GameConst.PlayerTag))
            {
                other.RegisterHit(_self);
                GameManager.Instance.VibrationManager.PlayVibration();
            }
            else if (other.CompareTag(GameConst.PlayerTag))
            {
                _self.RegisterHit(other);
                GameManager.Instance.VibrationManager.PlayVibration();
            }
        }
        
        // private void ApplyCollisionForce(PenguinController a, PenguinController b, ContactPoint contact)
        // {
        //     var rbA = a.Rigidbody;
        //     var rbB = b.Rigidbody;
        //
        //     Vector3 normal = contact.normal;
        //
        //     // relative velocity
        //     Vector3 relativeVel = rbA.velocity - rbB.velocity;
        //
        //     float velAlongNormal = Vector3.Dot(relativeVel, normal);
        //     
        //     // multiplier
        //     // float aFactor = b.OutgoingForceMultiplier * a.IncomingForceMultiplier;
        //     // float bFactor = a.OutgoingForceMultiplier * b.IncomingForceMultiplier;
        //     
        //     Vector3 impulseA = -velAlongNormal * normal * (aFactor - 1f);
        //     Vector3 impulseB =  velAlongNormal * normal * (bFactor - 1f);
        //     
        //     GameLogger.Log($"Collision Force: {impulseA} {a.name} vs {impulseB} {b.name}");
        //     rbA.velocity += impulseA;
        //     rbB.velocity += impulseB;
        // }
    }
}