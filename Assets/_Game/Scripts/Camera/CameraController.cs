using Game.Input;
using UnityEngine;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cinemachineTarget;
        [SerializeField] private PlayerInputHandler input;

        [Header("Camera Settings")]
        public float TopClamp = 70f;
        public float BottomClamp = -10f;
        public float CameraAngleOverride = 0f;
        public bool LockCameraPosition;
        public bool InvertY = false;

        private float _yaw;
        private float _pitch;

        private const float _threshold = 0.01f;

        private void Start()
        {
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

            cinemachineTarget.rotation = Quaternion.Euler(
                _pitch + CameraAngleOverride,
                _yaw,
                0f
            );
        }

        private static float ClampAngle(float angle, float min, float max)
        {
            if (angle < -360f) angle += 360f;
            if (angle > 360f) angle -= 360f;
            return Mathf.Clamp(angle, min, max);
        }

        public float CurrentYaw => _yaw;
    }
}
