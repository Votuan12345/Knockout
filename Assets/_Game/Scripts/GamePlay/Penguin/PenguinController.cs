using System;
using Game.Camera;
using UnityEngine;

namespace Game.Penguin
{
    [RequireComponent(typeof(Rigidbody))]
    public class PenguinController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] protected PenguinForceComponent force;

        protected Rigidbody _rb;

        public bool IsAlive { get; protected set; } = true;

        public Rigidbody Rigidbody => _rb;
        
        private Vector3 startPosition;
        private Vector3 startRotation;

        public event Action OnDeath;
        
        protected virtual void Awake()
        {
            if(_rb == null) _rb = GetComponent<Rigidbody>();
        }

        public virtual void Init()
        {
            startPosition = transform.position;
            startRotation = transform.eulerAngles;
            
            if(_rb == null) _rb = GetComponent<Rigidbody>();
        }
        
        public virtual void ExecuteAction()
        {
            if (!IsAlive)
                return;

            Vector3 direction = transform.forward;

            direction.y = 0f;
            
            if (direction.sqrMagnitude < 0.001f)
                return;

            direction.Normalize();

            float impulse = force.CurrentForce;

            _rb.AddForce(direction * impulse, ForceMode.Impulse);
        }

        public virtual void Kill()
        {
            if (!IsAlive)
                return;

            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_Water);
            
            IsAlive = false;

            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            ShowArrow(false);
            OnDeath?.Invoke();
        }

        public virtual void ResetGame()
        {
            IsAlive = true;
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            
            transform.position = startPosition;
            transform.eulerAngles = startRotation;
        }

        public virtual void ShowArrow(bool show)
        {
            if (!IsAlive) return;
            if(force.Arrow.gameObject.activeSelf == show) return;
            
            force.Arrow.gameObject.SetActive(show);
        }
        
        public virtual void StopVelocity()
        {
            if (!IsAlive) return;
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        public virtual void ReviveReset()
        {
            IsAlive = true;
        }
    }
}