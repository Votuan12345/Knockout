
using System;

namespace Game.Camera
{
    using UnityEngine;
    using Cinemachine;

    public class CameraSwitcher : MonoBehaviour
    {
        [Header("Virtual Cameras")]
        [SerializeField] private CinemachineVirtualCamera cameraFollow;
        [SerializeField] private CinemachineVirtualCamera cameraShop;
        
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

        private void Start()
        {
            SwitchToCameraFollow();
        }

        public void SwitchToCameraFollow()
        {
            if (cameraFollow != null && cameraShop != null)
            {
                cameraFollow.Priority = activePriority;
                cameraShop.Priority = inactivePriority;
            }
        }

        public void SwitchToCameraShop()
        {
            if (cameraFollow != null && cameraShop != null)
            {
                cameraFollow.Priority = inactivePriority;
                cameraShop.Priority = activePriority;
            }
        }

        public void ToggleCamera()
        {
            if (cameraFollow.Priority > cameraShop.Priority)
            {
                SwitchToCameraShop();
            }
            else
            {
                SwitchToCameraFollow();
            }
        }

        public void SwitchCamera(CameraType cameraType)
        {
            switch (cameraType)
            {
                case CameraType.Follow:
                    SwitchToCameraFollow();
                    break;
                case CameraType.Shop:
                    SwitchToCameraShop();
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