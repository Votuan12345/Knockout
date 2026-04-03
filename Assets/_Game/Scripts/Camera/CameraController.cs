using System;
using Game.Input;
using UnityEngine;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private Transform playerCharacter;
        [SerializeField] private Transform playerPenguin;
        [SerializeField] private Transform playerPenguinRoot;
        [SerializeField] private Rigidbody _penguinRigidbody;
        
        [SerializeField] private PlayerInputHandler input;

        [Header("Camera Settings")] public float TopClamp = 70f;
        public float BottomClamp = -10f;
        public float CameraAngleOverride = 0f;
        public bool LockCameraPosition;
        public bool InvertY = false;
        public float sensitivityCharacter = 0.22f;
        public float sensitivityPenguin = 0.15f;
        
        private float _yaw;
        private float _pitch;

        private const float _threshold = 0.01f;

        private Transform cinemachineTarget;
        
        public bool PenguinRotation { get; set; }
        
        private void Start()
        {
            cinemachineTarget = playerCharacter;

            _yaw = cinemachineTarget.rotation.eulerAngles.y;
        }

        private void LateUpdate()
        {
            RotateCamera();
        }

        private void RotateCamera()
        {
            if (input.Look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
//                float delta = IsMouse ? 1f : Time.deltaTime;
                _yaw += input.Look.x;

                float y = InvertY ? input.Look.y : -input.Look.y;
                _pitch += y;
            }

            _yaw = ClampAngle(_yaw, float.MinValue, float.MaxValue);
            _pitch = ClampAngle(_pitch, BottomClamp, TopClamp);
            
            if (cinemachineTarget == playerPenguin && PenguinRotation)
            {
                // cinemachineTarget.rotation = Quaternion.Euler(
                //     _pitch + CameraAngleOverride,
                //     playerPenguinRoot.eulerAngles.y,
                //     0f
                // );
                //
                // Vector3 rot = playerPenguinRoot.eulerAngles;
                // rot.y = _yaw;
                // playerPenguinRoot.eulerAngles = rot;  
                
                // Quaternion targetRotation = Quaternion.Euler(0f, _yaw, 0f);
                // _penguinRigidbody.MoveRotation(targetRotation);
                
                Vector3 rot = playerPenguinRoot.eulerAngles;
                rot.y = _yaw;
                playerPenguinRoot.eulerAngles = rot;
                
                // fix bug rb snap
                if (_penguinRigidbody != null)
                    _penguinRigidbody.rotation = playerPenguinRoot.rotation;
                
                cinemachineTarget.rotation = Quaternion.Euler(
                    _pitch + CameraAngleOverride,
                    playerPenguinRoot.eulerAngles.y,
                    0f
                );
            }
            else
            {
                cinemachineTarget.rotation = Quaternion.Euler(
                    _pitch + CameraAngleOverride,
                    _yaw,
                    0f
                );
                
                //GameLogger.Log("Rotated camera " + cinemachineTarget.name);
            }
        }

        private static float ClampAngle(float angle, float min, float max)
        {
            if (angle < -360f) angle += 360f;
            if (angle > 360f) angle -= 360f;
            return Mathf.Clamp(angle, min, max);
        }

        public void SwitchCamera(bool character)
        {
            if (character)
            {
                cinemachineTarget = playerCharacter;
                input.ChangeLookSensitivity(sensitivityCharacter);
            }
            else
            {
                PenguinRotation = true;
                cinemachineTarget = playerPenguin;
                input.ChangeLookSensitivity(sensitivityPenguin);
            }

            cinemachineTarget.localRotation = Quaternion.identity;
            _yaw = cinemachineTarget.rotation.eulerAngles.y;;
            _pitch = 0f;
        }

        public float CurrentYaw => _yaw;
        
        public void SyncYawWithPenguin()
        {
            if (playerPenguinRoot != null)
            {
                _yaw = playerPenguinRoot.eulerAngles.y;
            }
        }
    }
}