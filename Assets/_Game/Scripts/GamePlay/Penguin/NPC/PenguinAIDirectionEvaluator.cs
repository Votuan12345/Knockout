using UnityEngine;

namespace Game.Penguin
{
    public class PenguinAIDirectionEvaluator
    {
        // Config
        private const int DIR_COUNT = 8;
        private const float STEP_SIZE = 1.5f;
        private const int CHECK_STEPS = 3;
        private const float RAY_ORIGIN_Y = 0.3f;
        private const float RAY_DISTANCE = 1f;
        private const float HOLE_PENALTY = 12f;
        private const float EDGE_PENALTY = 5f;
        private const float ATTACK_MIN_SCORE = -HOLE_PENALTY * 0.4f; 
        
        private readonly LayerMask _groundLayer;
        private readonly Vector3[] _directions = new Vector3[DIR_COUNT];
        private readonly float[] _scores = new float[DIR_COUNT];

        public PenguinAIDirectionEvaluator(LayerMask groundLayer)
        {
            _groundLayer = groundLayer;

            // Precompute 8 directions
            for (int i = 0; i < DIR_COUNT; i++)
            {
                float angle = i * 360f / DIR_COUNT * Mathf.Deg2Rad;
                _directions[i] = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            }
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
        // Top-K pick: chọn ngẫu nhiên trong top K hướng có score cao nhất.
        // =============================================

        private Vector3 PickTopK(float randomness, int k = 3)
        {
            // Tìm top K index
            int bestA = -1, bestB = -1, bestC = -1;
            float sA = float.MinValue, sB = float.MinValue, sC = float.MinValue;

            // => sA >= sB >= sC
            for (int i = 0; i < DIR_COUNT; i++)
            {
                float s = _scores[i];
                if (s > sA)
                {
                    bestC = bestB;
                    sC = sB;
                    bestB = bestA;
                    sB = sA;
                    bestA = i;
                    sA = s;
                }
                else if (s > sB)
                {
                    bestC = bestB;
                    sC = sB;
                    bestB = i;
                    sB = s;
                }
                else if (s > sC)
                {
                    bestC = i;
                    sC = s;
                }
            }

            // Tất cả đều nguy hiểm
            if (sA < -HOLE_PENALTY * 0.5f) return Vector3.zero;

            // Weighted random pick từ top 3
            float totalW = Mathf.Max(0f, sA) + Mathf.Max(0f, sB) + Mathf.Max(0f, sC);
            if (totalW <= 0f) return bestA >= 0 ? _directions[bestA] : Vector3.zero;

            float rand = Random.Range(0f, totalW);
            float cum = Mathf.Max(0f, sA);
            if (rand <= cum) return bestA >= 0 ? _directions[bestA] : Vector3.zero;
            cum += Mathf.Max(0f, sB);
            if (rand <= cum) return bestB >= 0 ? _directions[bestB] : Vector3.zero;
            return bestC >= 0 ? _directions[bestC] : Vector3.zero;
        }

        /// <summary>
        /// Best: Tìm hướng tốt nhất, nhưng random có tỷ lệ trong 3 hướng tốt nhất
        /// Fallback: GetBestDirection → Vector3.zero
        /// </summary>
        public Vector3 GetBestDirection(Vector3 worldPos, Vector3 centerPos, Vector3 forward, float randomness = 0.2f)
        {
            for (int i = 0; i < DIR_COUNT; i++)
                _scores[i] = ScoreDirection(_directions[i], worldPos, centerPos, forward);

            return PickTopK(randomness);
        }
        
        /// <summary>
        /// Hide: tìm hướng an toàn nhất, tránh xa các target.
        /// Fallback: GetBestDirection → Vector3.zero
        /// </summary>
        public Vector3 GetHideDirection(Vector3 worldPos, Vector3 centerPos, Vector3 forward,
            Vector3[] targetPositions)
        {
            for (int i = 0; i < DIR_COUNT; i++)
                _scores[i] = ScoreDirection(_directions[i], worldPos, centerPos, forward);
            
            if (targetPositions != null)
            {
                for (int i = 0; i < DIR_COUNT; i++)
                {
                    foreach (var tPos in targetPositions)
                    {
                        Vector3 toTarget = (tPos - worldPos);
                        toTarget.y = 0f;
                        if (toTarget.sqrMagnitude < 0.001f) continue;
                        toTarget.Normalize();

                        float dot = Vector3.Dot(_directions[i], toTarget);
                        if (dot > 0f)
                            _scores[i] -= dot * 2f;
                    }
                }
            }

            // Tìm hướng score cao nhất còn an toàn
            int bestIdx = -1;
            float bestScore = float.MinValue;
            for (int i = 0; i < DIR_COUNT; i++)
            {
                if (_scores[i] > bestScore)
                {
                    bestScore = _scores[i];
                    bestIdx = i;
                }
            }

            // Fallback: nếu không có hướng an toàn → GetBestDirection bình thường
            if (bestIdx < 0 || bestScore < -HOLE_PENALTY * 0.5f)
                return GetBestDirection(worldPos, centerPos, forward);

            return _directions[bestIdx];
        }

        /// <summary>
        /// Attack: tìm hướng về phía target gần nhất mà phía trước không phải hố.
        /// Fallback: GetBestDirection → Vector3.zero
        /// </summary>
        public Vector3 GetAttackDirection(Vector3 worldPos, Vector3 centerPos, Vector3 forward,
            Vector3[] targetPositions)
        {
            if (targetPositions == null || targetPositions.Length == 0)
                return GetHideDirection(worldPos, centerPos, forward, null);

            // Tìm target gần nhất còn sống
            Vector3 nearestTargetPos = targetPositions[0];
            float minDist = float.MaxValue;

            foreach (var tPos in targetPositions)
            {
                float dist = (tPos - worldPos).sqrMagnitude;
                if (dist < minDist)
                {
                    minDist = dist;
                    nearestTargetPos = tPos;
                }
            }

            Vector3 toNearest = (nearestTargetPos - worldPos);
            toNearest.y = 0f;
            if (toNearest.sqrMagnitude < 0.001f)
                return GetHideDirection(worldPos, centerPos, forward, targetPositions);
            toNearest.Normalize();

            // Score các hướng: ưu tiên hướng gần target nhất + an toàn
            for (int i = 0; i < DIR_COUNT; i++)
            {
                _scores[i] = ScoreDirection(_directions[i], worldPos, centerPos, forward);

                float dot = Vector3.Dot(_directions[i], toNearest);
                // Hướng càng về phía target → bonus cao
                _scores[i] += Mathf.Max(0f, dot) * 3f;
            }

            // Tìm hướng tốt nhất về phía target mà còn an toàn
            int bestIdx = -1;
            float bestScore = float.MinValue;

            for (int i = 0; i < DIR_COUNT; i++)
            {
                // Chỉ chọn nếu hướng về phía target (dot > 0) và không phải hố
                float dot = Vector3.Dot(_directions[i], toNearest);
                if (dot > 0f && _scores[i] > bestScore && _scores[i] >= ATTACK_MIN_SCORE)
                {
                    bestScore = _scores[i];
                    bestIdx = i;
                }
            }

            // Fallback: không tìm được hướng attack an toàn → GetBestDirection bình thường
            if (bestIdx < 0)
                return GetBestDirection(worldPos, centerPos, forward);

            return _directions[bestIdx];
        }

        /// <summary>
        /// Random: tìm hướng an toàn ngẫu nhiên nhưng random không quan tâm hướng nào tốt hơn.
        /// Fallback: Vector3.zero
        /// </summary>
        public Vector3 GetRandomSafeDirection(Vector3 worldPos, Vector3 centerPos, Vector3 forward)
        {
            for (int i = 0; i < DIR_COUNT; i++)
                _scores[i] = ScoreDirection(_directions[i], worldPos, centerPos, forward);

            // Gom tất cả hướng an toàn (score >= 0)
            // Dùng fixed-size array tránh alloc
            int safeCount = 0;
            for (int i = 0; i < DIR_COUNT; i++)
                if (_scores[i] >= 0f)
                    safeCount++;

            if (safeCount == 0)
            {
                // Không có hướng an toàn → chọn hướng ít tệ nhất
                int bestIdx = 0;
                float bestScore = float.MinValue;
                for (int i = 0; i < DIR_COUNT; i++)
                    if (_scores[i] > bestScore)
                    {
                        bestScore = _scores[i];
                        bestIdx = i;
                    }

                return bestScore < -HOLE_PENALTY * 0.8f ? Vector3.zero : _directions[bestIdx];
            }

            // Random 1 trong các hướng an toàn
            int pick = Random.Range(0, safeCount);
            int cur = 0;
            for (int i = 0; i < DIR_COUNT; i++)
            {
                if (_scores[i] >= 0f)
                {
                    if (cur == pick) return _directions[i];
                    cur++;
                }
            }

            return Vector3.zero;
        }
    }
}