
using System;
using Sirenix.OdinInspector;
using UnityEngine.Serialization;

namespace Game.Camera
{
    using UnityEngine;
    using Cinemachine;

    public class CameraSwitcher : MonoBehaviour
    {
        [Header("Virtual Cameras")]
        [SerializeField] private CinemachineVirtualCamera cameraFollow;
        [SerializeField] private CinemachineVirtualCamera cameraPenguin;
        [SerializeField] private CameraController cameraController;
        
        [Header("Priority Settings")]
        [SerializeField] private int activePriority = 10;
        [SerializeField] private int inactivePriority = 0;
        
        private Cinemachine3rdPersonFollow _3RdPersonFollow;
        private Vector3 _oldDampingCameraFollow;

        private void Awake()
        {
            _3RdPersonFollow = cameraFollow.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
            _oldDampingCameraFollow = _3RdPersonFollow.Damping;
        }

        [Button("SwitchToCameraCharacter")]
        public void SwitchToCameraCharacter()
        {
            if (cameraFollow != null && cameraPenguin != null)
            {
                cameraFollow.Priority = activePriority;
                cameraPenguin.Priority = inactivePriority;
                
                cameraController.SwitchCamera(true);
            }
        }

        [Button("SwitchToCameraPenguin")]
        public void SwitchToCameraPenguin()
        {
            if (cameraFollow != null && cameraPenguin != null)
            {
                cameraFollow.Priority = inactivePriority;
                cameraPenguin.Priority = activePriority;
                
                cameraController.SwitchCamera(false);
            }
        }

        public void ToggleCamera()
        {
            if (cameraFollow.Priority > cameraPenguin.Priority)
            {
                SwitchToCameraPenguin();
            }
            else
            {
                SwitchToCameraCharacter();
            }
        }

        public void SwitchCamera(CameraType cameraType)
        {
            switch (cameraType)
            {
                case CameraType.Follow:
                    SwitchToCameraCharacter();
                    break;
                case CameraType.Shop:
                    SwitchToCameraPenguin();
                    break;
            }
        }

        public void ForceCameraPosition()
        {
            //cameraFollow.OnTargetObjectWarped(target, endPos - startPos);
            //.ForceCameraPosition(pos, rot);
        }

        public void SetDampingCameraFollow(Vector3 damping)
        {
            _3RdPersonFollow.Damping = damping;
        }

        public void ResetDampingCameraFollow()
        {
            _3RdPersonFollow.Damping = _oldDampingCameraFollow;
        }
    }

    public enum CameraType
    {
        Follow,
        Shop
    }
}