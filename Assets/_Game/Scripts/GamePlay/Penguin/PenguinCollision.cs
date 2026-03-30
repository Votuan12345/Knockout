using UnityEngine;

namespace Game.Penguin
{
    public class PenguinCollision : MonoBehaviour
    {
        [Header("Force Settings")]
        [SerializeField] private float forceMultiplier = 2.5f;
        [SerializeField] private float minImpact = 0.2f;

        [Header("Balance Settings")]
        [SerializeField] private float weakPushMultiplier = 0.85f;
        [SerializeField] private float strongPushMultiplier = 1.5f;
        [SerializeField] private float balanceThreshold = 0.5f;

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

            Rigidbody otherRb = other.Rigidbody;

            // ===== 1. Tính hướng va chạm chuẩn =====
            Vector3 axis = otherRb.position - _rb.position;
            axis.y = 0f;

            if (axis.sqrMagnitude < 0.001f)
                axis = transform.forward;

            axis.Normalize();

            // ===== 2. Tính relative velocity =====
            Vector3 relativeVelocity = _rb.velocity - otherRb.velocity;
            float totalSpeed = relativeVelocity.magnitude;
            
            float directional = Vector3.Dot(relativeVelocity.normalized, axis);
            directional = Mathf.Clamp(directional, 0.2f, 1f);

            float impact = totalSpeed * directional;
            
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_bodyCollide);
            other.RegisterHit(_self);
            _self.RegisterHit(other);
            
            if (impact < minImpact)
                return;

            // ===== 3. Tính “lực đối kháng” =====
            // float selfPower  = Vector3.Dot(_rb.velocity, axis) * _rb.mass;
            // float otherPower = Vector3.Dot(otherRb.velocity, axis) * otherRb.mass;
            //
            // float netForce = selfPower - otherPower;
            
            float relativeSpeed = Vector3.Dot(relativeVelocity, axis);
            
            Vector3 impulse = axis * impact * forceMultiplier;
            
            // ===== 4. Apply force =====
            if (Mathf.Abs(relativeSpeed) <= balanceThreshold)
            {
                // Cân bằng → bật ra nhẹ cả 2
                ApplyImpulse(_rb, impulse * weakPushMultiplier);
                ApplyImpulse(otherRb, -impulse * weakPushMultiplier);
                
                DebugLog("Hoa");
            }
            else if (relativeSpeed > 0f)
            {
                // Self thắng
                ApplyImpulse(_rb, impulse * weakPushMultiplier);
                ApplyImpulse(otherRb, -impulse * strongPushMultiplier);
                
                DebugLog("Self Win");
            }
            else
            {
                // Other thắng
                ApplyImpulse(_rb, impulse * strongPushMultiplier);
                ApplyImpulse(otherRb, -impulse * weakPushMultiplier);

                DebugLog("Other Win");
            }
        }

        private void ApplyImpulse(Rigidbody rb, Vector3 force)
        {
            force.y = 0f;
            rb.AddForce(force, ForceMode.Impulse);
        }

        private void DebugLog(string msg)
        {
            GameLogger.Log(gameObject.name + ": " + msg);
        }
    }
}