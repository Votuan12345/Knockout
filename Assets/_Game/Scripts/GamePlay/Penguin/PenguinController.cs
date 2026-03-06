using UnityEngine;

namespace Game.Penguin
{
    [RequireComponent(typeof(Rigidbody))]
    public class PenguinController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float forceMultiplier = 10f;
        [SerializeField] private float maxForce = 8f;

        private Rigidbody _rb;

        public bool IsAlive { get; private set; } = true;
        public Rigidbody Rigidbody => _rb;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void ExecuteAction(PenguinAction action)
        {
            if (!IsAlive) return;

            var dir = action.Direction.normalized;
            var force = Mathf.Clamp(action.Force, 0, maxForce);

            _rb.AddForce(dir * force * forceMultiplier, ForceMode.Impulse);
        }

        public void Kill()
        {
            IsAlive = false;
        }
    }
}