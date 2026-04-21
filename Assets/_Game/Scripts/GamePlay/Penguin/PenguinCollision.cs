using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Penguin
{
    public class PenguinCollision : MonoBehaviour
    {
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
            
            if (_self.IsSuperpowered)
            {
                LaunchOutOfArena(_self, other);
                return;
            }

            if (other.IsSuperpowered)
            {
                LaunchOutOfArena(other, _self);
                return;
            }
        }
        
        private void LaunchOutOfArena(PenguinController attacker, PenguinController target)
        {
            Vector3 dir = (target.transform.position - attacker.transform.position);
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) dir = attacker.transform.forward;
            dir.Normalize();
            
            Vector3 launchDir = dir + Vector3.up * 0.3f;
            launchDir.Normalize();

            target.Rigidbody.velocity = Vector3.zero;
            target.Rigidbody.AddForce(launchDir * attacker.EffectState.LaunchForce, ForceMode.Impulse);
        }
    }
}