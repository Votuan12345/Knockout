using System;
using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Cysharp.Threading.Tasks;
using System.Threading;
using Random = UnityEngine.Random;

namespace Game.Penguin
{
    public class PenguinNpcController : PenguinController
    {
        [Header("NPC Settings")] [SerializeField]
        private float rotateSpeed = 720f;

        [SerializeField] private float safeCheckDistance = 3f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private int maxRetryCount = 8;
        [ShowInInspector, ReadOnly] private ArenaTileGrid grid;
        
        private PenguinAIDirectionEvaluator evaluator;
        private Vector3 _chosenDirection;
        private Quaternion _targetRotation;
        private bool _isRotating;
        
        private CancellationTokenSource _deadCTS;
        
        // =============================================
        // Public API
        // =============================================
        
        public void SetTileGrid(ArenaTileGrid tileGrid)
        {
            grid = tileGrid;
            evaluator = new PenguinAIDirectionEvaluator(grid);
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
            return evaluator.GetBestDirection(transform.position);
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
                await UniTask.Delay(5000, cancellationToken: _deadCTS.Token);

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