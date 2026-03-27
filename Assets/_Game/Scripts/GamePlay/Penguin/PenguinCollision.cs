using UnityEngine;

namespace Game.Penguin
{
    public class PenguinCollision : MonoBehaviour
    {
        [SerializeField] private float forceMultiplier = 0.8f;
        [SerializeField] private float minImpact = 1.5f;
        
        private const float BALANCE_THRESHOLD = 0.5f;
        private const float mutipleImpact = 0.2f;
        private const float mutiplePush = 0.9f;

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
            if (!collision.gameObject.TryGetComponent<PenguinController>(out var other))
                return;
            
            if (_self.GetInstanceID() > other.GetInstanceID())
                return;
            
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_bodyCollide);
            
            float impact = collision.relativeVelocity.magnitude;
            if (impact < minImpact) return;
        
            Rigidbody otherRb = other.Rigidbody;
            
            Vector3 collisionAxis = (otherRb.position - _rb.position);
            collisionAxis.y = 0f;
            if (collisionAxis.sqrMagnitude < 0.001f)
                collisionAxis = transform.forward;
            collisionAxis.Normalize();
            
            float selfMomentum  = Vector3.Dot(_rb.velocity,       collisionAxis) * _rb.mass;
            float otherMomentum = Vector3.Dot(otherRb.velocity,  -collisionAxis) * otherRb.mass;
            
            float netForce = (selfMomentum - otherMomentum) * forceMultiplier;
            
            Vector3 selfForce;
            Vector3 otherForce;

            if (gameObject.CompareTag(GameConst.PlayerTag))
            {
                GameLogger.Log("V: " + collisionAxis);
                
            }
            if (Mathf.Abs(netForce) <= BALANCE_THRESHOLD)
            {
                // //  Cân bằng → cả 2 bật ra đều nhau
                selfForce = collisionAxis * impact * mutipleImpact;
                selfForce.y = 0f;
                
                otherForce = -collisionAxis * impact * mutipleImpact;
                otherForce.y = 0f;
                
                 _rb.AddForce(selfForce, ForceMode.Impulse);
                 otherRb.AddForce(otherForce, ForceMode.Impulse);
            }
            else if (netForce > 0f)
            {
                // Self thắng: other bị đẩy lùi mạnh, self bị chậm lại ít
                selfForce = collisionAxis * (impact - netForce) * mutipleImpact;
                selfForce.y = 0f;

                otherForce = -collisionAxis * (impact + netForce) * mutiplePush;
                otherForce.y = 0f;
                
                otherRb.AddForce(otherForce, ForceMode.Impulse);
                _rb.AddForce(selfForce, ForceMode.Impulse);

                if (gameObject.CompareTag(GameConst.PlayerTag))
                {
                    GameLogger.Log("Self Win");
                }
            }
            else
            {
                // Other thắng: self bị đẩy lùi mạnh, other bị chậm lại ít
                selfForce = collisionAxis * (impact - netForce) * mutiplePush; 
                selfForce.y = 0f;

                otherForce = -collisionAxis * (impact + netForce) * mutipleImpact;
                otherForce.y = 0f;
                
                _rb.AddForce(selfForce, ForceMode.Impulse);
                otherRb.AddForce(otherForce, ForceMode.Impulse);

                if (gameObject.CompareTag(GameConst.PlayerTag))
                {
                    GameLogger.Log("Other Win");
                }
            }
            
            //GameLogger.Log($"selfMomentum={selfMomentum:F2} otherMomentum={otherMomentum:F2} netForce={netForce:F2}");
        }
    }
}