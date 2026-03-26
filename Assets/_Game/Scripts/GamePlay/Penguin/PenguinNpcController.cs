using System;
using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Game.Penguin
{
    public class PenguinNpcController : PenguinController
    {
        [Header("NPC Settings")] 
        [SerializeField] private float rotateSpeed = 720f;

        [SerializeField] private float safeCheckDistance = 3f;
        [SerializeField] private int maxRetryCount = 8;
        [FormerlySerializedAs("groundLayerMask")] [SerializeField] private LayerMask platformLayerMask;
        [ShowInInspector, ReadOnly] private Vector3 ArenaCenter;
        
        private PenguinAIDirectionEvaluator evaluator;
        private Vector3 _chosenDirection;
        private Quaternion _targetRotation;
        private bool _isRotating;
        
        private CancellationTokenSource _deadCTS;
        
        // =============================================
        // Public API
        // =============================================

        public override void Init()
        {
            base.Init();
            evaluator = new PenguinAIDirectionEvaluator(platformLayerMask);
        }
        
        public void SetArenaCenter(Vector3 arenaCenter)
        {
            this.ArenaCenter = arenaCenter;
        }
        
        public void RandomDirAndForce()
        {
            int tier = Random.Range(1, 10);
            force.SetTier(tier);

            _chosenDirection = ChooseDirection();
        }

        public void ConfirmAndRotate()
        {
            if(_chosenDirection == Vector3.zero)  return;
            
            _targetRotation = Quaternion.LookRotation(_chosenDirection, Vector3.up);
            _isRotating = true;
        }

        public Vector3 ChosenDirection => _chosenDirection;

        public Vector3 ChooseDirection()
        {
            Vector3 center = ArenaCenter; // lấy từ ArenaController
            return evaluator.GetBestDirection(transform.position, center, transform.forward);
        }

        private void FixedUpdate()
        {
            if (!_isRotating) return;

            Quaternion next = Quaternion.RotateTowards(
                _rb.rotation,
                _targetRotation,
                rotateSpeed * Time.fixedDeltaTime
            );

            _rb.MoveRotation(next);

            if (Quaternion.Angle(_rb.rotation, _targetRotation) < 0.5f)
            {
                _rb.MoveRotation(_targetRotation);
                _isRotating = false;
            }
        }

        public override void Kill()
        {
            base.Kill();
            StartDeathSequence().Forget();
        }

        private async UniTaskVoid StartDeathSequence()
        {
            _deadCTS?.Cancel();
            _deadCTS?.Dispose();
            
            _deadCTS = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            
            try
            {
                await UniTask.Delay(2000, cancellationToken: _deadCTS.Token);

                gameObject.SetActive(false);
            }
            catch (System.OperationCanceledException)
            {
            }
        }

        public override void ReviveReset()
        {
            base.ReviveReset();
            _deadCTS?.Cancel();
            _deadCTS?.Dispose();
            _deadCTS = null;
        }
    }
}