using UnityEngine;

namespace Game.Penguin
{
    public class PenguinAIDirectionEvaluator
    {
        // Config
        private const int   DIR_COUNT       = 8;
        private const float STEP_SIZE       = 1.2f;  
        private const int   CHECK_STEPS     = 3;     
        private const float RAY_ORIGIN_Y    = 1f;  
        private const float RAY_DISTANCE    = 3f;   
        private const float HOLE_PENALTY    = 10f;
        private const float EDGE_PENALTY    = 5f;   

        private readonly LayerMask _groundLayer;

        // Cache directions (no GC)
        private readonly Vector3[] _directions = new Vector3[DIR_COUNT];
        private readonly float[]   _scores     = new float[DIR_COUNT];

        public PenguinAIDirectionEvaluator(LayerMask groundLayer)
        {
            _groundLayer = groundLayer;

            // Precompute 16 directions
            for (int i = 0; i < DIR_COUNT; i++)
            {
                float angle = i * 360f / DIR_COUNT * Mathf.Deg2Rad;
                _directions[i] = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            }
        }

        // =============================================
        // Public API
        // =============================================

        public Vector3 GetBestDirection(Vector3 worldPos, Vector3 centerPos, Vector3 forward, float randomness = 0.2f)
        {
            for (int i = 0; i < DIR_COUNT; i++)
                _scores[i] = ScoreDirection(_directions[i], worldPos, centerPos, forward);

            return PickTopK(randomness);
        }
        
        // =============================================
        // Tutorial Easy
        // =============================================
        public Vector3 GetWorstDirection(Vector3 worldPos, Vector3 centerPos, Vector3 forward)
        {
            for (int i = 0; i < DIR_COUNT; i++)
                _scores[i] = ScoreDirection(_directions[i], worldPos, centerPos, forward);
            
            int   worstIdx   = 0;
            float worstScore = float.MaxValue;

            for (int i = 0; i < DIR_COUNT; i++)
            {
                if (_scores[i] < worstScore)
                {
                    worstScore = _scores[i];
                    worstIdx   = i;
                }
            }

            return _directions[worstIdx];
        }

        // =============================================
        // Score
        // =============================================

        private float ScoreDirection(Vector3 dir, Vector3 worldPos, Vector3 centerPos, Vector3 forward)
        {
            float score = 0f;

            for (int step = 1; step <= CHECK_STEPS; step++)
            {
                Vector3 checkPos = worldPos + dir * (STEP_SIZE * step);

                if (!IsGrounded(checkPos))
                {
                    score -= HOLE_PENALTY / step;
                    break; 
                }
            }

            // CenterBias: ưu tiên đi về giữa map
            Vector3 toCenter = (centerPos - worldPos).normalized;
            score += Mathf.Max(0f, Vector3.Dot(dir, toCenter));

            // ForwardBias: ưu tiên đi thẳng
            score += Mathf.Max(0f, Vector3.Dot(forward, dir)) * 0.5f;

            return score;
        }
        
        // =============================================
        // Raycast check
        // =============================================

        private bool IsGrounded(Vector3 worldPos)
        {
            Vector3 origin = new Vector3(worldPos.x, worldPos.y + RAY_ORIGIN_Y, worldPos.z);
            return Physics.Raycast(origin, Vector3.down, RAY_DISTANCE, _groundLayer);
        }

        // =============================================
        // Top-K pick (no alloc)
        // =============================================

        private Vector3 PickTopK(float randomness, int k = 3)
        {
            // Tìm top K index
            int   bestA = -1, bestB = -1, bestC = -1;
            float sA    = float.MinValue, sB = float.MinValue, sC = float.MinValue;

            for (int i = 0; i < DIR_COUNT; i++)
            {
                float s = _scores[i];
                if (s > sA)       { bestC = bestB; sC = sB; bestB = bestA; sB = sA; bestA = i; sA = s; }
                else if (s > sB)  { bestC = bestB; sC = sB; bestB = i;     sB = s; }
                else if (s > sC)  { bestC = i;     sC = s; }
            }

            // Tất cả đều nguy hiểm
            if (sA < -HOLE_PENALTY * 0.5f) return Vector3.zero;

            // Weighted random pick từ top 3
            float totalW = Mathf.Max(0f, sA) + Mathf.Max(0f, sB) + Mathf.Max(0f, sC);
            if (totalW <= 0f) return bestA >= 0 ? _directions[bestA] : Vector3.zero;

            float rand = Random.Range(0f, totalW);
            float cum  = Mathf.Max(0f, sA);
            if (rand <= cum)          return bestA >= 0 ? _directions[bestA] : Vector3.zero;
            cum += Mathf.Max(0f, sB);
            if (rand <= cum)          return bestB >= 0 ? _directions[bestB] : Vector3.zero;
            return bestC >= 0 ? _directions[bestC] : Vector3.zero;
        }
    }
}