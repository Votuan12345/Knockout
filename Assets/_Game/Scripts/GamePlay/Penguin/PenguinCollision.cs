using UnityEngine;

namespace Game.Penguin
{
    public class PenguinCollision : MonoBehaviour
    {
        [SerializeField] private float pushForce = 5f;

        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.gameObject.TryGetComponent<PenguinController>(out var other))
                return;

            var dir = (other.transform.position - transform.position).normalized;

            var otherRb = other.Rigidbody;

            otherRb.AddForce(dir * pushForce, ForceMode.Impulse);
        }
    }
}