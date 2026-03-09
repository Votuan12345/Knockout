using UnityEngine;
using Game.Penguin;
using Sirenix.OdinInspector;

public class PenguinDebugMove : MonoBehaviour
{
    [SerializeField] private PenguinForceComponent forceComponent;
    [SerializeField] private PenguinController move;

    [Button("Test Tier")]
    private void TestTier(int tier)
    {
        forceComponent.SetTier(tier);    
    }
    
    [Button("Test force")]
    void TestForce()
    {
        move.ExecuteAction();
    }
}