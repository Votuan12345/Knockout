using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Game.Camera;
using Game.Input;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour, ICharacterActor
    {
        #region Fields
        [Header("References")]
        [SerializeField] private PlayerInputHandler input;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform checkGround;
        [SerializeField] private CharacterEvents events;
        [SerializeField] private GameObject smokeEffect;
        [SerializeField] private PlayerAttackController attackController;
        [SerializeField] private List<PlayerSkinManager> skinManagers;
        [SerializeField] private PlayerHitReaction hitReaction;
        [SerializeField] private PlayerBoosterInventory boosterInventory;
        
        [Header("Movement")]
        public float baseSpeed = 6f;
        public float rotationSmoothTime = 0.12f;
        public float speedChangeRate = 10f;

        [Header("Jump & Gravity")]
        public float JumpHeight = 1.8f;
        public float Gravity = -13f;
        public float JumpTimeout = 0.1f;
        public float FallTimeout = 0.15f;
        
        [Header("Grounded")]
        public bool Grounded;
        public float GroundedRadius = 0.28f;
        public LayerMask GroundLayers;
        public float castDistance = 0.15f;

        #endregion

        #region private + public ref
        private CharacterController _controller;
        
        [ShowInInspector, ReadOnly]
        private float _speed;
        private float _rotationVelocity;

        [ShowInInspector, ReadOnly]
        private float _verticalVelocity;

        private const float TerminalVelocity = -53f;

        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        public PlayerStateMachine PlayerFsm { get; private set; }
        public CharacterActionController ActionController => PlayerActionController;
        public PlayerInputHandler Input => input;
        public float VerticalVelocity => _verticalVelocity;
        public bool IsPlayer { get; set; }
        public Transform Transform => transform;
        public bool CanAttack { get; set; }
        public StateMachine Fsm { get; }
        public CharacterController CharacterController => _controller;
        public GameObject SmokeEffect => smokeEffect;
        public PlayerHitReaction HitReaction => hitReaction;
        public PlayerActionController PlayerActionController { get; private set; }
        #endregion
        
        #region Init
        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }
        
        private void Start()
        {
            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
            
            PlayerFsm = new PlayerStateMachine(this, animator);
            PlayerActionController = new PlayerActionController(this, animator);

            events.Init(this);
            hitReaction.Init(this);
            attackController.Init(this, transform);
            if (skinManagers != null)
            {
                foreach (var skinManager in skinManagers)
                {
                    skinManager.Init();
                }
            }
            
            boosterInventory.OnActivePickupChanged += ShowPickUI;

            IsPlayer = true;
            CanAttack = true;
            PlayerFsm.ChangeState(PlayerFsm.IdleState);
        }

        #endregion
        private void Update()
        {
            Attack();
            CollectCard();
            
            PlayerFsm.OnUpdate();
            ActionController.Tick();
            UpdateGrounded();
        }

        #region ===== PUBLIC API (State sẽ gọi) =====

        public void TickMove(Vector2 moveInput, bool analogMovement)
        {
            MoveInternal(moveInput, analogMovement);
        }

        public void TickJump(bool jumpPressed)
        {
            HandleJump(jumpPressed);
        }

        public void TickGravity()
        {
            ApplyGravity();
        }
        
        #endregion

        #region ===== INTERNAL LOGIC =====

        private void UpdateGrounded()
        {
            Grounded = Physics.SphereCast(
                checkGround.position,
                GroundedRadius,
                Vector3.down,
                out var hit,
                castDistance,
                GroundLayers,
                QueryTriggerInteraction.Ignore
            );
        }
        
        private void MoveInternal(Vector2 moveInput, bool analogMovement)
        {
            if (PlayerFsm.CurrentState == PlayerFsm.HitState)
            { 
                MoveHitOnly();
                return;
            } 
            
            MoveNormal(moveInput, analogMovement);
        }

        private void MoveNormal(Vector2 moveInput, bool analogMovement)
        {
            var speed = baseSpeed;
            var targetSpeed = speed;
            
            if (moveInput == Vector2.zero)
                targetSpeed = 0f;

            var currentSpeed = new Vector3(
                _controller.velocity.x,
                0,
                _controller.velocity.z
            ).magnitude;

            var inputMagnitude = analogMovement ? moveInput.magnitude : 1f;
 
            _speed = Mathf.Lerp(
                currentSpeed,
                targetSpeed * inputMagnitude,
                Time.deltaTime * speedChangeRate
            );
            _speed = Mathf.Round(_speed * 1000f) / 1000f;

            var inputDir = new Vector3(moveInput.x, 0, moveInput.y).normalized;

            if (moveInput != Vector2.zero)
            {
                var targetRotation =
                    Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg +
                    cameraController.CurrentYaw;

                var rotation = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetRotation,
                    ref _rotationVelocity,
                    rotationSmoothTime
                );

                transform.rotation = Quaternion.Euler(0, rotation, 0);
            }

            var moveDir = transform.forward;

            _controller.Move(
                moveDir * (_speed * Time.deltaTime) +
                Vector3.up * (_verticalVelocity * Time.deltaTime)
            );
        }
        
        public void MoveHitOnly()
        {
            var hitMove = hitReaction.ConsumeDisplacement();

            _controller.Move(hitMove);
        }
        
        private void HandleJump(bool jumpPressed)
        {
            if (!Grounded)
            {
                return;
            }

            _fallTimeoutDelta = FallTimeout;

            if (_verticalVelocity < 0f)
                _verticalVelocity = -2f;

            if (jumpPressed && _jumpTimeoutDelta <= 0f)
            {
                _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                _jumpTimeoutDelta = JumpTimeout;
            }

            if (_jumpTimeoutDelta >= 0f)
                _jumpTimeoutDelta -= Time.deltaTime;
        }

        private void ApplyGravity()
        {
            if (!Grounded)
            {
                if (_fallTimeoutDelta >= 0f)
                    _fallTimeoutDelta -= Time.deltaTime;
            }

            if (_verticalVelocity > TerminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }

        #endregion

        #region Attack

        private void Attack()
        {
            if(!CanAttack) return;
            if (PlayerFsm.CurrentState == PlayerFsm.HitState) return;

            if (!input.Attack) return;
            ActionController.TryStart(PlayerActionController.attackAction);
        }
        public void TakeDamage()
        {
            attackController.Anim_OnAttack();
        }

        public void ResetAttack()
        {
            ResetAttackAsync().Forget();
        }

        private async UniTask ResetAttackAsync()
        {
            var token = this.GetCancellationTokenOnDestroy();

            if (CanAttack) return;

            try
            {
                if (ActionController.CurrentAction is PlayerAttackAction attackAction)
                {
                    ActionController.EndCurrent();
                    await UniTask.Delay(TimeSpan.FromSeconds(0.25f), cancellationToken: token);
                    
                    attackController.ShowAttackEffect(false);
                    CanAttack = true;
                }
            }
            catch (OperationCanceledException) { }
        }
        #endregion

        #region Hit
        public void HitTaken(HitInfo hit)
        {
            CanAttack = true;
            PlayerFsm.ChangeState(PlayerFsm.HitState);
            attackController.ShowAttackEffect(false);
            ActionController.EndCurrent();
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void EndHit()
        {
            hitReaction.EndHit();

            DelayEndHit().Forget();
        }

        private async UniTask DelayEndHit()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));

            if (Grounded)
                PlayerFsm.ChangeState(PlayerFsm.IdleState);
            else
                PlayerFsm.ChangeState(PlayerFsm.FallState);
        }

        #endregion

        #region CollectCard

        private void CollectCard()
        {
            if (input.CollectCard && boosterInventory.CanCollect)
                boosterInventory.Collect();
        }
        #endregion

        #region Event
        private void ShowPickUI(bool show)
        {
            GameplayUIManager.Instance.InGameUI.ShowPickUpUI(show);
        }
        #endregion
        
        private void OnDisable()
        {
            CanAttack = true;
            attackController.ShowAttackEffect(false);
            
            if (PlayerActionController.CurrentAction == PlayerActionController.attackAction)
            {
                PlayerActionController.EndCurrent();    
            }

            if(PlayerFsm.CurrentState == PlayerFsm.HitState)
            {
                hitReaction.EndHit();
            }

            PlayerFsm.ChangeState(PlayerFsm.IdleState);
            ShowPickUI(false);
        }
        
#if UNITY_EDITOR
        [Button("GetState")]
        private void GetState()
        {
            GameLogger.Log(PlayerFsm.CurrentState.ToString());
        }
#endif
    }
}
