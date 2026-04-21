using GogoGaga.OptimizedRopesAndCables;
using UnityEngine;

public class Anchor : MonoBehaviour
{
    [SerializeField] private Rope rope;
    [SerializeField] private Transform endPoint;
    
    public void SetEndPoint(Transform endPoint)
    {
        rope.SetEndPoint(endPoint);
    }

    public void ResetEndPoint()
    {
        if (rope.EndPoint != endPoint && endPoint != null)
        {
            rope.SetEndPoint(endPoint);
        }
    }
}