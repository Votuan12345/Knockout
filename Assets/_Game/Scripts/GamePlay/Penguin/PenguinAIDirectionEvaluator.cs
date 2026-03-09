using UnityEngine;

public class PenguinAIDirectionEvaluator
{
    private readonly ArenaTileGrid grid;

    private const int CHECK_DISTANCE = 3;
    private float randomness;
    
    static readonly Vector2Int[] Directions =
    {
        new(1,0),
        new(1,1),
        new(0,1),
        new(-1,1),
        new(-1,0),
        new(-1,-1),
        new(0,-1),
        new(1,-1)
    };
    
    public PenguinAIDirectionEvaluator(ArenaTileGrid grid)
    {
        this.grid = grid;
        //this.randomness = Random.Range(0.1f, 0.3f);
    }

    public Vector3 GetBestDirection(Vector3 position)
    {
        Vector2Int origin = grid.WorldToGrid(position);

        float bestScore = float.MinValue;
        Vector3 bestDir = Vector3.forward;
        
        foreach (var d in Directions)
        {
            float score = EvaluateDirection(origin, d);

            score += Random.Range(-randomness, randomness);

            if (score > bestScore)
            {
                bestScore = score;

                bestDir = new Vector3(d.x, 0, d.y).normalized;
            }
        }
        return bestDir;
    }

    private float EvaluateDirection(Vector2Int origin, Vector2Int dir)
    {
        float score = 0f;

        for (int step = 1; step <= CHECK_DISTANCE; step++)
        {
            int x = origin.x + dir.x * step;
            int z = origin.y + dir.y * step;

            if (!grid.IsTileActive(x, z))
            {
                GameLogger.Log("Cell " + origin.x + " " + origin.y + " " + dir.x + " " + dir.y);
                score -= 100f;
                break;
            }

            score += 1f;
        }

        return score;
    }
}