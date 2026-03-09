using UnityEngine;

namespace Game.Penguin
{
    public class PenguinCollision : MonoBehaviour
    {
        [SerializeField] private float forceMultiplier = 1.3f;
        [SerializeField] private float minImpact = 0.5f;

        private PenguinController _self;

        private void Awake()
        {
            _self = GetComponent<PenguinController>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.gameObject.TryGetComponent<PenguinController>(out var other))
                return;

            float impact = collision.relativeVelocity.magnitude;
            if (impact < minImpact)
                return;
            
            if (_self.GetInstanceID() > other.GetInstanceID())
                return;
            
            Vector3 direction = collision.GetContact(0).normal;
            float force = impact * forceMultiplier;
            
            _self.Rigidbody.AddForce(-direction * force, ForceMode.Impulse);
            other.Rigidbody.AddForce(direction * force, ForceMode.Impulse);
        }
    }
}