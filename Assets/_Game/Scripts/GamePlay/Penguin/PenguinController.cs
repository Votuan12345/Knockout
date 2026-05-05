using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Game.Penguin
{
    [RequireComponent(typeof(Rigidbody))]
    public class PenguinController : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] protected PenguinForceComponent force;
        [SerializeField] protected IceCube iceCube;
        [SerializeField] protected GameObject superPowerObject;
        [SerializeField] protected Anchor anchor;
        [SerializeField] protected SuperCannon superCannon;
        [SerializeField] protected Spinjitzu spinjitzu;
        [SerializeField] protected GameObject fireAura;
        [SerializeField] protected Mushroom mushroom;
        [SerializeField] protected MeteorSpawner meteorSpawner;
        [SerializeField] protected Transform model;
        
        #region Effect Modifier

        private PenguinEffectState effectState;
        public PenguinEffectState EffectState => effectState;
        protected float alphaInvimcible = 0.7f;
        
        public bool  IsInvincible   => EffectState.IsInvincible;
        public bool  IsFreeze       => EffectState.IsFreeze;
        public bool  IsSuperpowered => EffectState.IsSuperpowered;
        public bool  IsAnchorReturn => EffectState.IsAnchorReturn;
        public bool IsSuperCannon => EffectState.IsSuperCannon;
        public bool IsSpinjitzu =>  EffectState.IsSpinjitzu;
        public bool IsGiantGrowth => EffectState.IsGiantGrowth;
        public bool IsMushroom => EffectState.IsMushroom;
        
        public void ResetEffectModifiers()
        {
            EffectState.Reset();
            ApplyEffectVisuals();
        }

        public PenguinForceComponent ForceComponent => force;
        public MeteorSpawner MeteorSpawner => meteorSpawner;
        public Meteor GetMeteor() => meteorSpawner.Get();
        public IReadOnlyList<Transform> GetMeteorSpawnPoints() => meteorSpawner.GetMeteorSpawnPoints();
        
        #endregion

        protected Rigidbody _rb;

        public bool IsAlive { get; protected set; } = true;
        public Vector3 ScaleOrigin { get; protected set; }
        public Rigidbody Rigidbody => _rb;
        public float MassOrigin { get; protected set; } = 1f;
        
        public Transform Model => model;
        public Anchor GetAnchor => anchor;
        public Mushroom GetMushroom => mushroom;
        public Spinjitzu GetSpinjitzu => spinjitzu;
        
        private Vector3 startPosition;
        private Vector3 startRotation;
        
        public event Action OnDeath;

        protected CancellationTokenSource _deadCTS;
        public PenguinController LastAttacker { get; private set; }
        public float LastHitTime { get; private set; }

        private const float HIT_MEMORY_DURATION = 3.5f;

        protected virtual void Awake()
        {
            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody>();
                MassOrigin = _rb.mass;
            }
            
            ScaleOrigin = transform.localScale;
        }

        public virtual void Init()
        {
            startPosition = transform.position;
            startRotation = transform.eulerAngles;
            
            effectState = new PenguinEffectState();
            
            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody>();
                MassOrigin = _rb.mass;
            }
            
            if(mushroom != null) mushroom.Init(this);
            if (spinjitzu != null) spinjitzu.Init(this);
            if(iceCube != null) iceCube.Init(this);
            if(superCannon != null) superCannon.Init(this);
            if(meteorSpawner != null) meteorSpawner.Init(this);
        }

        public virtual void ExecuteAction()
        {
            if (!IsAlive || IsFreeze)
                return;

            Vector3 direction = transform.forward;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                return;

            direction.Normalize();
            
            if (IsSuperCannon)
            {
                if (superCannon != null)
                {
                    superCannon.Shoot(direction * force.CurrentForce);
                }
                return; 
            }
            
            float currentMass = _rb.mass;
            float impulse = force.CurrentForce * (currentMass / MassOrigin);
            
            _rb.AddForce(direction * impulse, ForceMode.Impulse);
        }

        public virtual void ShowArrow(bool show)
        {
            if (!IsAlive) return;
            if (force.Arrow.gameObject.activeSelf == show) return;

            force.Arrow.gameObject.SetActive(show);
        }
        
        public void SetSizeMultiplier(float sizeMultiplier)
        {
            _rb.mass = MassOrigin * sizeMultiplier;
        }
        
        public void ResetSize()
        {
            _rb.mass = MassOrigin;
        }
    
        #region Hit

        public void RegisterHit(PenguinController attacker)
        {
            if(attacker == this) return;
            
            LastAttacker = attacker;
            LastHitTime = Time.time;
        }

        public bool WasRecentlyHit()
        {
            return Time.time - LastHitTime <= HIT_MEMORY_DURATION;
        }

        #endregion

        #region Kill
        
        public virtual void Kill(bool showEffect = true)
        {
            if (!IsAlive || IsAnchorReturn)
                return;

            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_Water);

            IsAlive = false;
            
            EnterTweenMode();

            SetFreezeRositionX(_rb, false);
            SetFreezeRositionZ(_rb, false);
            ShowArrow(false);

            if(showEffect) PlayDeathEffect().Forget();
            else gameObject.SetActive(false);
            
            OnDeath?.Invoke();
        }

        private async UniTaskVoid PlayDeathEffect()
        {
            _deadCTS?.Cancel();
            _deadCTS?.Dispose();

            _deadCTS = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

            await UniTask.Yield(PlayerLoopTiming.FixedUpdate, _deadCTS.Token);

            float randomAngle = UnityEngine.Random.Range(60f, 90f);
            float direction = UnityEngine.Random.value > 0.5f ? 1f : -1f;
            float randomZ = UnityEngine.Random.Range(-30f, 30f);

            Vector3 targetRotation = new Vector3(
                randomAngle * direction,
                _rb.rotation.eulerAngles.y,
                randomZ
            );

            try
            {
                GameplayManager.Instance.ShowSplashEffect(transform.position).Forget();

                await transform
                    .DORotate(targetRotation, 0.4f)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .ToUniTask(cancellationToken: _deadCTS.Token);

                _rb.rotation = transform.rotation;
                
                await UniTask.Delay(2000, cancellationToken: _deadCTS.Token);

                gameObject.SetActive(false);
            }
            catch (OperationCanceledException)
            {
            }
        }

        #endregion

        #region Set Rb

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

        #endregion

        #region Reset

        public virtual void ResetHit()
        {
            LastAttacker = null;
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

            ResetHit();
            ResetEffectModifiers();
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

            _rb.isKinematic = false;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.useGravity = true;

            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;

            SetFreezeRositionX(_rb, true);
            SetFreezeRositionZ(_rb, true);

            transform.position = startPosition;
            transform.eulerAngles = startRotation;

            ResetHit();
            ResetEffectModifiers();
        }

        #endregion

        #region Physics

        public void EnterTweenMode()
        {
            if (_rb == null) return;

            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;

            _rb.isKinematic = true;
            _rb.useGravity = false;
            _rb.interpolation = RigidbodyInterpolation.None;
        }

        public void ExitTweenMode()
        {
            if (_rb == null) return;

            _rb.position = transform.position;
            _rb.rotation = transform.rotation;

            _rb.isKinematic = false;
            _rb.useGravity = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;

            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        #endregion

        #region Invisible

        private static readonly int Surface = Shader.PropertyToID("_Surface");
        private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");
        private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
        private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int Color1 = Shader.PropertyToID("_Color");
        
        public static Material[] CreateFadeMaterials(Material[] originalMats, float alpha)
        {
            if (originalMats.Length == 0) return null;
            
            int count = originalMats.Length;

            Material[] fadeMats = new Material[count];

            for (int i = 0; i < count; i++)
            {
                var original = originalMats[i];

                if (original == null)
                {
                    fadeMats[i] = null;
                    continue;
                }

                // Clone material
                Material mat = new Material(original);

                // =========================
                // Convert to Transparent
                // =========================

                if (mat.HasProperty(Surface)) // URP Lit
                {
                    mat.SetFloat(Surface, 1f); // Transparent
                    mat.SetFloat(ZWrite, 0f);
                    mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                    mat.SetInt(SrcBlend, (int)UnityEngine.Rendering.BlendMode.DstColor);
                    mat.SetInt(DstBlend, (int)UnityEngine.Rendering.BlendMode.Zero);
                    
                    mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                }
                else if (mat.HasProperty("_Mode")) // Built-in Standard
                {
                    mat.SetFloat("_Mode", 2f); // Fade mode

                    mat.SetInt(SrcBlend, (int)UnityEngine.Rendering.BlendMode.DstColor);
                    mat.SetInt(DstBlend, (int)UnityEngine.Rendering.BlendMode.Zero);
                    
                    //mat.SetInt(SrcBlend, (int)UnityEngine.Rendering.BlendMode.One);
                    //mat.SetInt(DstBlend, (int)UnityEngine.Rendering.BlendMode.One);
                    mat.SetInt(ZWrite, 0);

                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

                    mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                }

                // =========================
                // Set Alpha
                // =========================

                if (mat.HasProperty(BaseColor)) // URP
                {
                    Color c = mat.GetColor(BaseColor);
                    c.a = alpha;
                    mat.SetColor(BaseColor, c);
                }
                else if (mat.HasProperty(Color1)) // Built-in
                {
                    Color c = mat.color;
                    c.a = alpha;
                    mat.color = c;
                }

                fadeMats[i] = mat;
            }

            return fadeMats;
        }

        #endregion

        #region Booster

        public virtual void ApplyEffectVisuals()
        {
            if (fireAura != null && fireAura.gameObject.activeSelf != IsGiantGrowth)
                fireAura.SetActive(IsGiantGrowth);
            
            if (superPowerObject != null && superPowerObject.activeSelf != IsSuperpowered)
                superPowerObject.SetActive(IsSuperpowered);

            if (anchor != null && anchor.gameObject.activeSelf != IsAnchorReturn)
                anchor.gameObject.SetActive(EffectState.IsAnchorReturn);
            
            if(iceCube != null && iceCube.gameObject.activeSelf != IsFreeze) 
                iceCube.gameObject.SetActive(EffectState.IsFreeze);

            if (superCannon != null && superCannon.gameObject.activeSelf != IsSuperCannon)
            {
                superCannon.gameObject.SetActive(EffectState.IsSuperCannon);
                
                if(!IsSuperCannon) superCannon.Stop();
            }

            if (spinjitzu != null && spinjitzu.gameObject.activeSelf != IsSpinjitzu)
            {
                spinjitzu.gameObject.SetActive(EffectState.IsSpinjitzu);
            }

            if (mushroom != null && mushroom.gameObject.activeSelf != IsMushroom)
            {
                mushroom.gameObject.SetActive(EffectState.IsMushroom);
            }
        }
        #endregion
    }
}