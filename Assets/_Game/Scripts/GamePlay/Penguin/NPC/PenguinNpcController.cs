using System;
using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Cysharp.Threading.Tasks;
using System.Threading;
using EPOOutline;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Game.Penguin
{
    public class PenguinNpcController : PenguinController
    {
        [Header("NPC Settings")] 
        [SerializeField] private float rotateSpeed = 720f;
        [SerializeField] private LayerMask platformLayerMask;
        [SerializeField] private Outlinable outlinable;
        [SerializeField] private NpcArrowSkinManager arrowSkinManager;
        [SerializeField] private NpcModelSkinManager modelSkinManager;
        [ShowInInspector, ReadOnly] private Vector3 ArenaCenter;
        
        private PenguinAIDirectionEvaluator evaluator;
        private Vector3 _chosenDirection;
        private Quaternion _targetRotation;
        private bool _isRotating;
        
        private BotBehavior _behavior = BotBehavior.Random;
        private Vector3[]   _targetPositions;
        private Vector3 targetTutorial;

        public void SetBehavior(BotBehavior behavior) => _behavior = behavior;
        public BotBehavior Behavior => _behavior;

        // =============================================
        // Public API
        // =============================================

        public override void Init()
        {
            base.Init();
            evaluator = new PenguinAIDirectionEvaluator(platformLayerMask);
            
            arrowSkinManager.Init(this, outlinable);
            modelSkinManager.Init(this, outlinable);
        }

        public void SetArenaCenter(Vector3 arenaCenter)
        {
            this.ArenaCenter = arenaCenter;
        }

        public void SetTargerTutorial(Vector3 targetTutorial)
        {
            this.targetTutorial = targetTutorial;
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
                BotBehavior.Tutorial => ChooseTutorialDirection(),
                _                  => ChooseRandomDirection()
            };

            // Force theo behavior
            int tier = _behavior switch
            {
                BotBehavior.Attack => Random.Range(force.MinTier + 2, force.SoftMaxTier), // mạnh
                BotBehavior.Hide   => Random.Range(force.MinTier + 1, force.MidTier + 1), // vừa
                BotBehavior.Random => Random.Range(force.MinTier + 1, force.SoftMaxTier),    // bất kỳ
                BotBehavior.Tutorial => force.MinTier,
                _                  => Random.Range(force.MinTier + 1, force.SoftMaxTier)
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
            => evaluator.GetBestDirection(
                transform.position, ArenaCenter, transform.forward);
        
        private Vector3 ChooseTutorialDirection()
            => (targetTutorial - transform.position).normalized;

        public void ShowOutLine(bool showOutLine)
        {
            if(outlinable == null) return;

            outlinable.enabled = showOutLine;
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
        
        //========Editor========
        // Thêm vào PenguinNpcController.cs
    #if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (evaluator == null) return;

        Vector3 origin = transform.position;

        // ── Vẽ 8 hướng raycast check ────────────────────────────────
        int   dirCount  = 8;
        float stepSize  = 1.5f;
        int   checkSteps = 3;
        float rayOriginY = 0.3f;
        float rayDist    = 1f;

        for (int i = 0; i < dirCount; i++)
        {
            float   angle = i * 360f / dirCount * Mathf.Deg2Rad;
            Vector3 dir   = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));

            for (int step = 1; step <= checkSteps; step++)
            {
                Vector3 checkPos = origin + dir * (stepSize * step);
                Vector3 rayOrigin = new Vector3(checkPos.x, checkPos.y + rayOriginY, checkPos.z);

                bool grounded = Physics.Raycast(rayOrigin, Vector3.down, rayDist);

                // Xanh = có ground, Đỏ = hố
                Gizmos.color = grounded ? new Color(0f, 1f, 0f, 0.4f) : new Color(1f, 0f, 0f, 0.6f);
                Gizmos.DrawSphere(checkPos, 0.15f);
                
                // Vẽ tia raycast xuống dưới
                Gizmos.color = grounded ? new Color(0f, 1f, 0f, 0.2f) : new Color(1f, 0f, 0f, 0.3f);
                Gizmos.DrawLine(rayOrigin, rayOrigin + Vector3.down * rayDist);
                if (!grounded) break; // dừng như logic thật
            }
        }

        // ── Vẽ hướng được chọn ──────────────────────────────────────
        if (_chosenDirection != Vector3.zero)
        {
            // Mũi tên hướng chọn — màu theo behavior
            Gizmos.color = _behavior switch
            {
                BotBehavior.Hide   => Color.cyan,
                BotBehavior.Attack => Color.red,
                BotBehavior.Random => Color.yellow,
                _                  => Color.white
            };

            Vector3 end = origin + _chosenDirection * 2.5f;
            Gizmos.DrawLine(origin + Vector3.up * 0.5f, end);
            Gizmos.DrawSphere(end, 0.2f);
        }

        // ── Label thông tin ─────────────────────────────────────────
        UnityEditor.Handles.color = Color.white;
        UnityEditor.Handles.Label(
            origin + Vector3.up * 2f,
            $"{gameObject.name}\n" +
            $"Behavior: {_behavior}\n" +
            $"Alive: {IsAlive}\n" +
            $"Dir: {_chosenDirection:F2}"
        );

        // ── Vẽ target positions ──────────────────────────────────────
        if (_targetPositions != null)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f); // cam
            foreach (var tPos in _targetPositions)
            {
                if (tPos == Vector3.zero) continue;
                Gizmos.DrawLine(origin + Vector3.up * 0.5f, tPos + Vector3.up * 0.5f);
                Gizmos.DrawSphere(tPos + Vector3.up * 0.5f, 0.15f);
            }
        }

        // ── Vẽ ArenaCenter ───────────────────────────────────────────
        Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
        Gizmos.DrawWireSphere(ArenaCenter, 0.3f);
        Gizmos.DrawLine(origin, ArenaCenter);
    }
    #endif
        }
}