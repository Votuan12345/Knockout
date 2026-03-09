using Unity.VisualScripting;
using UnityEngine;

public class PenguinAIDirectionEvaluator
{
    private readonly ArenaTileGrid _grid;

    private const int DIRECTION_COUNT = 16;
    private const int CHECK_DISTANCE = 3;
    private const float SAFE_SCORE_PER_STEP = 1f;
    private const float HOLE_PENALTY = 999f;

    private readonly Vector2Int[] _directions;
    private readonly float[] _scores;

    public PenguinAIDirectionEvaluator(ArenaTileGrid grid)
    {
        _grid = grid;

        _directions = new Vector2Int[DIRECTION_COUNT];
        _scores = new float[DIRECTION_COUNT];

        // Precompute 16 dir
        for (int i = 0; i < DIRECTION_COUNT; i++)
        {
            float angle = i * (360f / DIRECTION_COUNT) * Mathf.Deg2Rad;
            _directions[i] = new Vector2Int(
                Mathf.RoundToInt(Mathf.Sin(angle)),
                Mathf.RoundToInt(Mathf.Cos(angle))
            );
        }
    }

    /// <summary>
    /// Returns the best direction of movement in Vector3 form.
    /// </summary>
    public Vector3 GetBestDirection(Vector3 worldPos, float randomness = 0.2f)
    {
        Vector2Int origin = _grid.WorldToGrid(worldPos);

        float bestScore = float.MinValue;
        int bestIndex = 0;

        for (int i = 0; i < DIRECTION_COUNT; i++)
        {
            _scores[i] = EvaluateDirection(origin, _directions[i]);
            _scores[i] += Random.Range(0f, randomness);

            if (_scores[i] > bestScore)
            {
                bestScore = _scores[i];
                bestIndex = i;
            }
        }

        // If all directions are dangerous → stay still
        if (bestScore < 0f) return Vector3.zero;

        var d = _directions[bestIndex];
        return new Vector3(d.x, 0f, d.y).normalized;
    }

    private float EvaluateDirection(Vector2Int origin, Vector2Int dir)
    {
        float score = 0f;

        for (int step = 1; step <= CHECK_DISTANCE; step++)
        {
            var checkPos = new Vector2Int(
                origin.x + dir.x * step,
                origin.y + dir.y * step
            );

            if (!_grid.IsTileActive(checkPos))
            {
                // ✅ Return immediately upon encountering a hole; no further action will be considered.
                return -(HOLE_PENALTY / step);// The closer the hole → the bigger the penalty
            }

            // The farther the square → the higher the point (to go further)
            score += SAFE_SCORE_PER_STEP * step;
        }

        return score;
    }
}