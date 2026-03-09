using UnityEngine;
using System.Collections.Generic;

namespace Game.Penguin
{
    public class PenguinNpcController : PenguinController
    {
        [Header("NPC Settings")]
        [SerializeField] private float rotateSpeed = 720f;
        [SerializeField] private float safeCheckDistance = 3f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private int maxRetryCount = 8;
        [SerializeField] private ArenaTileGrid grid;
        
        private PenguinAIDirectionEvaluator evaluator;
        private Vector3 _chosenDirection;
        private Quaternion _targetRotation;
        private bool _isRotating;

        // =============================================
        // Public API
        // =============================================
        protected override void Awake()
        {
            base.Awake();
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
            _targetRotation = Quaternion.LookRotation(_chosenDirection, Vector3.up);
            _isRotating = true;
        }

        public Vector3 ChosenDirection => _chosenDirection;
        
        public Vector3 ChooseDirection()
        {
            return evaluator.GetBestDirection(transform.position);
        }
        
        // =============================================
        // Update
        // =============================================

        private void Update()
        {
            if (!_isRotating) return;

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                _targetRotation,
                rotateSpeed * Time.deltaTime
            );

            if (Quaternion.Angle(transform.rotation, _targetRotation) < 0.5f)
            {
                transform.rotation = _targetRotation;
                _isRotating = false;
            }
        }
    }
}