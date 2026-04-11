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
        
        private BotBehavior _behavior = BotBehavior.Random;
        private Vector3[]   _targetPositions;

        public void SetBehavior(BotBehavior behavior) => _behavior = behavior;
        
        // =============================================
        // Public API
        // =============================================

        public override void Init()
        {
            base.Init();
            evaluator = new PenguinAIDirectionEvaluator(platformLayerMask);
        }
        
        public void InitTargets(IReadOnlyList<PenguinController> allPenguins)
        {
            int count = 0;
            foreach (var p in allPenguins)
                if (p != this) count++;

            _targetPositions = new Vector3[count];
        }
        
        public void UpdateTargetPositions(IReadOnlyList<PenguinController> allPenguins)
        {
            int idx = 0;
            foreach (var p in allPenguins)
            {
                if (p == this || !p.IsAlive) continue;
                if (idx >= _targetPositions.Length) break;
                _targetPositions[idx++] = p.transform.position;
            }
            
            for (int i = idx; i < _targetPositions.Length; i++)
                _targetPositions[i] = Vector3.zero;
        }
        
        public void RandomDirAndForce()
        {
            _chosenDirection = _behavior switch
            {
                BotBehavior.Hide   => ChooseHideDirection(),
                BotBehavior.Attack => ChooseAttackDirection(),
                BotBehavior.Random => ChooseRandomDirection(),
                _                  => ChooseRandomDirection()
            };

            // Force theo behavior
            int tier = _behavior switch
            {
                BotBehavior.Attack => Random.Range(force.CenterTier, force.MaxTier + 1), // mạnh
                BotBehavior.Hide   => Random.Range(force.MinTier, force.CenterTier + 1), // vừa
                BotBehavior.Random => Random.Range(force.MinTier, force.MaxTier + 1),    // bất kỳ
                _                  => Random.Range(force.MinTier, force.MaxTier + 1)
            };

            force.SetTier(tier);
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
        
        private Vector3 ChooseHideDirection()
            => evaluator.GetHideDirection(
                transform.position, ArenaCenter, transform.forward, _targetPositions);

        private Vector3 ChooseAttackDirection()
            => evaluator.GetAttackDirection(
                transform.position, ArenaCenter, transform.forward, _targetPositions);

        private Vector3 ChooseRandomDirection()
            => evaluator.GetRandomSafeDirection(
                transform.position, ArenaCenter, transform.forward);
        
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
                    GameplayUIManager.Instance.ShowRewardPopup();
                    
                    GameLogger.Log(gameObject.name + " Reward Killed");
                }
            }
            
            base.Kill();
        }

        public override void ResetGame()
        {
            base.ResetGame();
            _behavior = BotBehavior.Random; 
        }
    }
}