using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Game.Penguin
{
    [System.Serializable]
    public struct SplashEffectInfo
    {
        public MapId MapId;
        public GameObject SplashEffect;
    }
    
    [RequireComponent(typeof(Rigidbody))]
    public class PenguinController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] protected PenguinForceComponent force;
        [SerializeField] protected List<SplashEffectInfo> splashEffects;
        
        protected Rigidbody _rb;

        public bool IsAlive { get; protected set; } = true;

        public Rigidbody Rigidbody => _rb;
        
        private Vector3 startPosition;
        private Vector3 startRotation;

        public event Action OnDeath;

        private GameObject splashEffectOb;
        
        protected CancellationTokenSource _deadCTS;
        
        protected virtual void Awake()
        {
            if(_rb == null) _rb = GetComponent<Rigidbody>();
        }

        public virtual void Init()
        {
            startPosition = transform.position;
            startRotation = transform.eulerAngles;
            
            if(_rb == null) _rb = GetComponent<Rigidbody>();

            if (splashEffectOb == null)
            {
                var currentMapId = GameManager.Instance.CurrentMapId;
            
                if (splashEffects != null && splashEffects.Count > 0)
                {
                    splashEffectOb = splashEffects.Find(x => x.MapId == currentMapId).SplashEffect;
                    splashEffectOb.SetActive(false);
                }
            }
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
            _rb.isKinematic = true;
            
            SetFreezeRositionX(_rb, false);
            SetFreezeRositionZ(_rb, false);
            ShowArrow(false);
            
            PlayDeathEffect().Forget();
            OnDeath?.Invoke();
        }
        

        public virtual void ShowArrow(bool show)
        {
            if (!IsAlive) return;
            if(force.Arrow.gameObject.activeSelf == show) return;
            
            force.Arrow.gameObject.SetActive(show);
        }
        
        private async UniTaskVoid PlayDeathEffect()
        {
            _deadCTS?.Cancel();
            _deadCTS?.Dispose();
            
            _deadCTS = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            
            float randomAngle = UnityEngine.Random.Range(60f, 90f);
            float direction   = UnityEngine.Random.value > 0.5f ? 1f : -1f;
            float randomZ     = UnityEngine.Random.Range(-30f, 30f);

            Vector3 targetRotation = new Vector3(
                randomAngle * direction,
                _rb.rotation.eulerAngles.y,
                randomZ
            );

            try
            {
                await transform
                    .DORotate(targetRotation, 0.4f)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .ToUniTask(cancellationToken: _deadCTS.Token);

                if (splashEffectOb != null)
                {
                    splashEffectOb.SetActive(true);
                }
                
                await UniTask.Delay(2000, cancellationToken: _deadCTS.Token);
                
                gameObject.SetActive(false);
            }
            catch (OperationCanceledException)
            {

            }
        }
        
        protected virtual void SetFreezeRositionX(Rigidbody rb, bool freeze)
        {
            if (freeze)
                rb.constraints |= RigidbodyConstraints.FreezeRotationX;
            else
                rb.constraints &= ~RigidbodyConstraints.FreezeRotationX;
        }
        
        protected virtual void SetFreezeRositionZ(Rigidbody rb, bool freeze)
        {
            if (freeze)
                rb.constraints |= RigidbodyConstraints.FreezeRotationZ;
            else
                rb.constraints &= ~RigidbodyConstraints.FreezeRotationZ;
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
            
            if (_deadCTS != null)
            {
                _deadCTS.Cancel();
                _deadCTS.Dispose();
                _deadCTS = null;
            }
            
            SetFreezeRositionX(_rb, true);
            SetFreezeRositionZ(_rb, true);
        }
        
        public virtual void ResetGame()
        {
            IsAlive = true;
            
            if (_deadCTS != null)
            {
                _deadCTS.Cancel();
                _deadCTS.Dispose();
                _deadCTS = null;
            }
            
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            SetFreezeRositionX(_rb, true);
            SetFreezeRositionZ(_rb, true);
            
            transform.position = startPosition;
            transform.eulerAngles = startRotation;
            _rb.isKinematic = false;
        }
    }
}