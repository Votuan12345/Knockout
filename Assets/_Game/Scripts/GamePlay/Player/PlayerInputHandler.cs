using Sirenix.OdinInspector;
using UnityEngine;
using Lean.Touch;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Game.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [Header("Character Input Values")]
        public Vector2 Move;
        public Vector2 Look;
        public bool Jump;
        public bool Attack;
        public bool CollectCard;
        
        [Header("Look Sensitivity")]
        public float LookSensitivity = 0.22f;

        [Header("Movement Settings")]
        public bool AnalogMovement;

        [Header("Mobile UI References")]
        public FloatingJoystick MoveJoystick;

        private Vector2 _swipeLook;
        
        [ShowInInspector]
        private bool IsMobileBuild;
        private LeanFinger _lookFinger;
        private bool _canSwipeLook;
        
        public Vector2 SwipeLook => _swipeLook;
#if ENABLE_INPUT_SYSTEM
        private PlayerInputActions _actions;
#endif

        private void Awake()
        {
            if (Application.isMobilePlatform)
            {
                IsMobileBuild = true;
            }
            else
            {
                IsMobileBuild = false;
            }

#if ENABLE_INPUT_SYSTEM
            if (!IsMobileBuild)
            {
                _actions = new PlayerInputActions();
            }
#endif
        }

        private void OnEnable()
        {
#if ENABLE_INPUT_SYSTEM
            if (!IsMobileBuild)
            {
                _actions.Enable();

                _actions.Player.Move.performed += OnMove;
                _actions.Player.Move.canceled += OnMove;

                _actions.Player.Jump.performed += OnJump;
                _actions.Player.Jump.canceled += OnJump;
                
            }
#endif

            // LeanTouch for both PC and Mobile
            LeanTouch.OnFingerDown += OnFingerDown;
            LeanTouch.OnFingerUpdate += OnFingerUpdate;
            LeanTouch.OnFingerUp += OnFingerUp;
        }

        private void OnDisable()
        {
#if ENABLE_INPUT_SYSTEM
            if (!IsMobileBuild && _actions != null)
            {
                _actions.Player.Move.performed -= OnMove;
                _actions.Player.Move.canceled -= OnMove;

                _actions.Player.Jump.performed -= OnJump;
                _actions.Player.Jump.canceled -= OnJump;
                
                _actions.Disable();
            }
#endif

            LeanTouch.OnFingerDown -= OnFingerDown;
            LeanTouch.OnFingerUpdate -= OnFingerUpdate;
            LeanTouch.OnFingerUp -= OnFingerUp;
        }

        private void Update()
        {
            // Mobile: Get move from joystick
            if (IsMobileBuild && MoveJoystick != null)
            {
                Move = MoveJoystick.Direction;
            }
        }

        private void LateUpdate()
        {
            // Reset swipe look every frame (gesture-based)
            _swipeLook = Vector2.zero;

            // reset one-shot inputs
            Jump = false;
            Attack = false;
            CollectCard = false;
        }

#if ENABLE_INPUT_SYSTEM
        /* ================= PC INPUT CALLBACKS ================= */

        private void OnMove(InputAction.CallbackContext ctx)
        {
            Move = ctx.ReadValue<Vector2>();
        }

        private void OnJump(InputAction.CallbackContext ctx)
        {
            if(ctx.performed)
                Jump = true;
        }
#endif

        /* ================= UI BUTTON CLICK ================= */
        public void OnJumpButtonClick()
        {
            Jump = true;
        }

        public void OnAttackButtonClick()
        {
            Attack = true;
        }

        public void OnCollectCardButtonClick()
        {
            CollectCard = true;
        }
        
        /* ================= LEAN TOUCH LOOK ================= */

        private void OnFingerDown(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                _canSwipeLook = false;
                return;
            }

            _canSwipeLook = true;
            _lookFinger = finger;
        }

        private void OnFingerUpdate(LeanFinger finger)
        {
            if (!_canSwipeLook)
                return;

            if (finger != _lookFinger)
                return;

            // Vuốt -> look
            _swipeLook = finger.ScreenDelta * LookSensitivity;
            Look = _swipeLook;
        }

        private void OnFingerUp(LeanFinger finger)
        {
            if (finger != _lookFinger)
                return;

            _canSwipeLook = false;
            _lookFinger = null;

            Look = Vector2.zero;
        }

        public void ChangeLookSensitivity(float sensitivity)
        {
            LookSensitivity = sensitivity;
        }
    }
}