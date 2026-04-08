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
        [FormerlySerializedAs("groundLayerMask")] [SerializeField] private LayerMask platformLayerMask;
        [ShowInInspector, ReadOnly] private Vector3 ArenaCenter;
        
        private PenguinAIDirectionEvaluator evaluator;
        private Vector3 _chosenDirection;
        private Quaternion _targetRotation;
        private bool _isRotating;
        
        private bool _isEasyMode;
        public void SetEasyMode(bool easy) => _isEasyMode = easy;
        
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
            if (_isEasyMode)
            {
                force.SetTier(Random.Range(force.CenterTier, force.MaxTier + 1));
                _chosenDirection = evaluator.GetWorstDirection(
                    transform.position, ArenaCenter, transform.forward);
            }
            else
            {
                int tier = Random.Range(force.MinTier, force.MaxTier + 1);
                force.SetTier(tier);
                _chosenDirection = ChooseDirection();
            }
        }
        
        public async UniTask ConfirmAndRotate(CancellationToken token)
        {
            if (_chosenDirection == Vector3.zero) return;

            _targetRotation = Quaternion.LookRotation(_chosenDirection, Vector3.up);
            _isRotating     = true;

            try
            {
                await UniTask.WaitUntil(
                    () => !_isRotating,
                    cancellationToken: token
                );
            }
            catch (OperationCanceledException)
            {
                _isRotating = false;
            }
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
            if (WasRecentlyHit() && LastAttacker != null && IsAlive)
            {
                if (LastAttacker.CompareTag(GameConst.PlayerTag))
                {
                    //GameManager.Instance.RewardHitPenguin(15);
                    GameplayUIManager.Instance.ShowRewardPopup();
                    
                    GameLogger.Log(gameObject.name + " Reward Killed");
                }
            }
            
            base.Kill();
        }

        public override void ResetGame()
        {
            base.ResetGame();

            _isEasyMode = false;
        }
    }
}